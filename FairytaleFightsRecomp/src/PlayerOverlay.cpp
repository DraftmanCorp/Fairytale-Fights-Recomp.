#include "PlayerOverlay.h"

#include <rex/gpu/graphics_system.h>
#include <rex/hid/input_system.h>
#include <rex/hid/pad.h>
#include <rex/input_keys.h>
#include <rex/settings_registry.h>
#include <rex/setting.h>
#include <rex/ui/ui_system.h>

#include <imgui.h>

#include <windows.h>

#include <atomic>
#include <chrono>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <memory>
#include <string>
#include <thread>

namespace {

struct PadButtonDef {
  const char* name;
  u16 pad_bit;
};

constexpr PadButtonDef kPadButtons[] = {
    {"A", rex::hid::kPadA},
    {"B", rex::hid::kPadB},
    {"X", rex::hid::kPadX},
    {"Y", rex::hid::kPadY},
    {"LB", rex::hid::kPadLeftShoulder},
    {"RB", rex::hid::kPadRightShoulder},
    {"L3", rex::hid::kPadLeftThumb},
    {"R3", rex::hid::kPadRightThumb},
    {"Start", rex::hid::kPadStart},
    {"Back", rex::hid::kPadBack},
    {"DUp", rex::hid::kPadDPadUp},
    {"DDown", rex::hid::kPadDPadDown},
    {"DLeft", rex::hid::kPadDPadLeft},
    {"DRight", rex::hid::kPadDPadRight},
};
constexpr int kPadButtonCount = static_cast<int>(sizeof(kPadButtons) / sizeof(kPadButtons[0]));

std::atomic<bool> g_stop{true};
std::thread g_thread;
std::atomic<u16> g_combo_mask{0};
std::atomic<bool> g_capturing{false};
rex::ui::IUISystem* g_ui = nullptr;
rex::hid::IInputSystem* g_input = nullptr;

u16 ParseComboMask(const std::string& combo) {
  u16 mask = 0;
  size_t start = 0;
  while (start < combo.size()) {
    size_t plus = combo.find('+', start);
    std::string part = combo.substr(start, plus == std::string::npos ? std::string::npos : plus - start);
    size_t a = part.find_first_not_of(" \t");
    size_t b = part.find_last_not_of(" \t");
    if (a != std::string::npos) part = part.substr(a, b - a + 1);
    for (const PadButtonDef& def : kPadButtons) {
      if (part == def.name) {
        mask |= def.pad_bit;
        break;
      }
    }
    if (plus == std::string::npos) break;
    start = plus + 1;
  }
  int count = 0;
  for (u16 m = mask; m; m = static_cast<u16>(m & (m - 1))) ++count;
  return count == 2 ? mask : 0;
}

void RefreshComboMask() {
  auto r = REX_SETTINGS().Find("overlay.pad_combo");
  if (!r) {
    g_combo_mask.store(0);
    return;
  }
  g_combo_mask.store(ParseComboMask((*r)->GetText()));
}

struct XInputGamepad {
  u16 buttons;
  u8 left_trigger;
  u8 right_trigger;
  i16 thumb_lx;
  i16 thumb_ly;
  i16 thumb_rx;
  i16 thumb_ry;
};
struct XInputState {
  u32 packet_number;
  XInputGamepad gamepad;
};
typedef DWORD(WINAPI* XInputGetStateFn)(DWORD user, XInputState* state);

XInputGetStateFn GetXInputGetState() {
  static XInputGetStateFn fn = nullptr;
  static bool tried = false;
  if (!tried) {
    tried = true;
    HMODULE lib = LoadLibraryW(L"xinput1_4.dll");
    if (!lib) lib = LoadLibraryW(L"xinput9_1_0.dll");
    if (lib) fn = reinterpret_cast<XInputGetStateFn>(GetProcAddress(lib, "XInputGetState"));
  }
  return fn;
}

// Converts the pad button mask used by the launcher to XInput button bits.
u16 ToXInputMask(u16 mask) {
  struct Map {
    u16 rex_bit;
    u16 xinput_bit;
  };
  static constexpr Map kMap[] = {
      {rex::hid::kPadA, 0x1000},         {rex::hid::kPadB, 0x2000},
      {rex::hid::kPadX, 0x4000},         {rex::hid::kPadY, 0x8000},
      {rex::hid::kPadLeftShoulder, 0x0100}, {rex::hid::kPadRightShoulder, 0x0200},
      {rex::hid::kPadLeftThumb, 0x0040}, {rex::hid::kPadRightThumb, 0x0080},
      {rex::hid::kPadStart, 0x0010},     {rex::hid::kPadBack, 0x0020},
      {rex::hid::kPadDPadUp, 0x0001},    {rex::hid::kPadDPadDown, 0x0002},
      {rex::hid::kPadDPadLeft, 0x0004},  {rex::hid::kPadDPadRight, 0x0008},
  };
  u16 out = 0;
  for (const Map& m : kMap) {
    if (mask & m.rex_bit) out |= m.xinput_bit;
  }
  return out;
}

void PadThread() {
  bool was_down = false;
  while (!g_stop.load()) {
    if (!g_ui) {
      was_down = false;
      std::this_thread::sleep_for(std::chrono::milliseconds(16));
      continue;
    }
    const u16 xmask = ToXInputMask(g_combo_mask.load());
    bool down = false;
    XInputGetStateFn get_state = GetXInputGetState();
    if (xmask != 0 && get_state) {
      for (DWORD user = 0; user < 4 && !down; ++user) {
        XInputState state{};
        if (get_state(user, &state) == 0 && (state.gamepad.buttons & xmask) == xmask) down = true;
      }
    }
    if (down && !was_down && !g_capturing.load()) {
      g_ui->PostTask([] {
        if (g_ui) g_ui->ToggleOverlay("player");
      });
    }
    was_down = down;
    std::this_thread::sleep_for(std::chrono::milliseconds(16));
  }
}

rex::SettingBase* FindSetting(const char* name) {
  auto r = REX_SETTINGS().Find(name);
  return r ? *r : nullptr;
}

bool GetBool(const char* name, bool def = false) {
  rex::SettingBase* s = FindSetting(name);
  return s ? s->GetText() == "true" : def;
}

void SetBool(const char* name, bool v) {
  (void)REX_SETTINGS().SetText(name, v ? "true" : "false");
}

int GetInt(const char* name, int def = 0) {
  rex::SettingBase* s = FindSetting(name);
  return s ? std::atoi(s->GetText().c_str()) : def;
}

void SetInt(const char* name, int v) {
  (void)REX_SETTINGS().SetText(name, std::to_string(v));
}

double GetDouble(const char* name, double def = 0.0) {
  rex::SettingBase* s = FindSetting(name);
  return s ? std::atof(s->GetText().c_str()) : def;
}

void SetDouble(const char* name, double v) {
  char buf[64];
  std::snprintf(buf, sizeof(buf), "%.4f", v);
  (void)REX_SETTINGS().SetText(name, buf);
}

std::string GetString(const char* name, const char* def = "") {
  rex::SettingBase* s = FindSetting(name);
  return s ? s->GetText() : def;
}

void SetString(const char* name, const std::string& v) {
  (void)REX_SETTINGS().SetText(name, v);
}

bool ComboString(const char* label, const char* setting, const char* const* values,
                 const char* const* labels, int count) {
  const std::string cur = GetString(setting);
  int idx = 0;
  for (int i = 0; i < count; ++i) {
    if (cur == values[i]) {
      idx = i;
      break;
    }
  }
  ImGui::SetNextItemWidth(220.0f);
  if (ImGui::Combo(label, &idx, labels, count)) {
    SetString(setting, values[idx]);
    return true;
  }
  return false;
}

bool ComboInt(const char* label, const char* setting, const int* values,
              const char* const* labels, int count) {
  const int cur = GetInt(setting);
  int idx = 0;
  for (int i = 0; i < count; ++i) {
    if (cur == values[i]) {
      idx = i;
      break;
    }
  }
  ImGui::SetNextItemWidth(220.0f);
  if (ImGui::Combo(label, &idx, labels, count)) {
    SetInt(setting, values[idx]);
    return true;
  }
  return false;
}

void SetPadCombo(int a, int b) {
  const std::string combo = std::string(kPadButtons[a].name) + "+" + kPadButtons[b].name;
  SetString("overlay.pad_combo", combo);
  RefreshComboMask();
}

class PlayerOverlay final : public rex::ui::DialogBase {
 public:
  bool Draw(ImGuiIO& io) override;
  bool WantsExclusiveInput() const override { return !capturing_; }

 private:
  bool capturing_ = false;
  int capture_first_ = -1;
  u16 prev_buttons_ = 0;
};

bool PlayerOverlay::Draw(ImGuiIO& io) {
  (void)io;
  g_capturing.store(capturing_);
  ImGui::SetNextWindowSize(ImVec2(560, 560), ImGuiCond_FirstUseEver);
  if (!ImGui::Begin("Player Settings##player", nullptr, ImGuiWindowFlags_NoCollapse)) {
    ImGui::End();
    return true;
  }

  ImGui::TextDisabled("Only the options a player needs. Changes apply immediately unless marked (restart).");

  ImGui::SeparatorText("Display");
  {
    const bool fs = GetBool("ui.fullscreen", true);
    const bool ex = GetBool("ui.fullscreen_exclusive", false);
    int mode = ex ? 2 : (fs ? 1 : 0);
    const char* modes[] = {"Windowed", "Borderless fullscreen", "Exclusive fullscreen"};
    ImGui::TextUnformatted("Window mode");
    ImGui::SameLine(220.0f);
    ImGui::SetNextItemWidth(220.0f);
    if (ImGui::Combo("##window_mode", &mode, modes, 3)) {
      SetBool("ui.fullscreen", mode != 0);
      SetBool("ui.fullscreen_exclusive", mode == 2);
    }

    const char* res_values[] = {"1280x720", "1600x900", "1920x1080", "2560x1440", "3840x2160"};
    ImGui::TextUnformatted("Resolution");
    ImGui::SameLine(220.0f);
    ComboString("##resolution", "ui.resolution", res_values, res_values, 5);

    bool letterbox = GetBool("gpu.xenos.present_letterbox", true);
    ImGui::TextUnformatted("Keep 16:9 (letterbox)");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##letterbox", &letterbox)) SetBool("gpu.xenos.present_letterbox", letterbox);

    const double ct = GetDouble("ui.cursor_timeout", 0.0);
    bool hide = ct > 0.0;
    ImGui::TextUnformatted("Hide cursor when idle");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##hide_cursor", &hide)) SetDouble("ui.cursor_timeout", hide ? 2.0 : 0.0);
  }

  ImGui::SeparatorText("Performance");
  {
    bool vsync = GetBool("gpu.vsync", true);
    ImGui::TextUnformatted("VSync");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##vsync", &vsync)) SetBool("gpu.vsync", vsync);

    double fl = GetDouble("gpu.frame_limit", 0.0);
    bool limit = fl > 0.0;
    ImGui::TextUnformatted("Limit FPS");
    ImGui::SameLine(220.0f);
    if (vsync) ImGui::BeginDisabled();
    if (ImGui::Checkbox("##fps_limit", &limit)) {
      SetDouble("gpu.frame_limit", limit ? 60.0 : 0.0);
      fl = limit ? 60.0 : 0.0;
    }
    if (limit && !vsync) {
      const int fps_values[] = {30, 60};
      const char* fps_labels[] = {"30 FPS", "60 FPS"};
      int fps = static_cast<int>(std::lround(fl));
      int fps_idx = (fps <= 30) ? 0 : 1;
      ImGui::SameLine();
      ImGui::SetNextItemWidth(140.0f);
      if (ImGui::Combo("##fps", &fps_idx, fps_labels, 2)) {
        SetDouble("gpu.frame_limit", static_cast<double>(fps_values[fps_idx]));
      }
    }
    if (vsync) ImGui::EndDisabled();

    const int aniso_values[] = {-1, 0, 2, 3, 4, 5};
    const char* aniso_labels[] = {"Game default", "Off", "2x", "4x", "8x", "16x"};
    ImGui::TextUnformatted("Anisotropic filter");
    ImGui::SameLine(220.0f);
    ComboInt("##aniso", "gpu.anisotropic_override", aniso_values, aniso_labels, 6);

    bool async = GetBool("gpu.xenos.async_shader_compilation", true);
    ImGui::TextUnformatted("Async shader compile");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##async_shaders", &async)) SetBool("gpu.xenos.async_shader_compilation", async);

    bool store = GetBool("gpu.xenos.store_shaders", true);
    ImGui::TextUnformatted("Shader cache on disk");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##store_shaders", &store)) SetBool("gpu.xenos.store_shaders", store);

    bool show_stats = GetBool("overlay.show_stats", false);
    ImGui::TextUnformatted("Show FPS and driver");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##show_stats", &show_stats)) SetBool("overlay.show_stats", show_stats);
  }

  ImGui::SeparatorText("Input");
  {
    bool vibration = GetBool("hid.vibration", true);
    ImGui::TextUnformatted("Controller vibration");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##vibration", &vibration)) SetBool("hid.vibration", vibration);

    int ldz = static_cast<int>(std::lround(GetDouble("hid.left_stick_deadzone", 0.0) * 100.0));
    ImGui::TextUnformatted("Left stick deadzone");
    ImGui::SameLine(220.0f);
    ImGui::SetNextItemWidth(220.0f);
    if (ImGui::SliderInt("##left_dz", &ldz, 0, 95, "%d%%")) {
      SetDouble("hid.left_stick_deadzone", ldz / 100.0);
    }

    int rdz = static_cast<int>(std::lround(GetDouble("hid.right_stick_deadzone", 0.0) * 100.0));
    ImGui::TextUnformatted("Right stick deadzone");
    ImGui::SameLine(220.0f);
    ImGui::SetNextItemWidth(220.0f);
    if (ImGui::SliderInt("##right_dz", &rdz, 0, 95, "%d%%")) {
      SetDouble("hid.right_stick_deadzone", rdz / 100.0);
    }

    bool mnk = GetBool("hid.mnk_mode", false);
    ImGui::TextUnformatted("Keyboard as gamepad");
    ImGui::SameLine(220.0f);
    if (ImGui::Checkbox("##mnk", &mnk)) SetBool("hid.mnk_mode", mnk);

    const std::string combo = GetString("overlay.pad_combo", "L3+R3");
    ImGui::TextUnformatted("Overlay shortcut");
    ImGui::SameLine(220.0f);
    ImGui::TextUnformatted(combo.empty() ? "Off" : combo.c_str());
    ImGui::SameLine();
    if (ImGui::Button("Set")) {
      capturing_ = true;
      capture_first_ = -1;
      prev_buttons_ = 0;
    }
    ImGui::SameLine();
    if (ImGui::Button("Off")) {
      SetString("overlay.pad_combo", "");
      RefreshComboMask();
    }
    if (capturing_) {
      ImGui::TextColored(ImVec4(1.0f, 0.75f, 0.2f, 1.0f), "Press two controller buttons... (Esc to cancel)");
      if (capture_first_ >= 0) {
        ImGui::Text("First: %s", kPadButtons[capture_first_].name);
      }
      u16 buttons = 0;
      if (g_input) {
        for (u32 user = 0; user < 4; ++user) {
          auto r = g_input->GetState(user);
          if (r) buttons |= r->state.buttons;
        }
      }
      const u16 pressed = static_cast<u16>(buttons & ~prev_buttons_);
      prev_buttons_ = buttons;
      if (ImGui::IsKeyPressed(ImGuiKey_Escape)) {
        capturing_ = false;
      } else if (pressed) {
        int pressed_idx[4];
        int count = 0;
        for (int i = 0; i < kPadButtonCount && count < 4; ++i) {
          if (pressed & kPadButtons[i].pad_bit) pressed_idx[count++] = i;
        }
        if (capture_first_ < 0) {
          if (count >= 2) {
            SetPadCombo(pressed_idx[0], pressed_idx[1]);
            capturing_ = false;
          } else if (count == 1) {
            capture_first_ = pressed_idx[0];
          }
        } else {
          for (int j = 0; j < count; ++j) {
            if (pressed_idx[j] != capture_first_) {
              SetPadCombo(capture_first_, pressed_idx[j]);
              capturing_ = false;
              break;
            }
          }
        }
      }
    }
  }

  ImGui::Separator();
  if (ImGui::Button("Exit game")) {
    TerminateProcess(GetCurrentProcess(), 0);
  }
  ImGui::SameLine();
  ImGui::TextDisabled("Press F4 (or your controller shortcut) to close.");
  ImGui::End();
  return true;
}

// Small always-on readout at the top-left corner, shown when overlay.show_stats is on.
class StatsDialog final : public rex::ui::DialogBase {
 public:
  bool Draw(ImGuiIO& io) override {
    (void)io;
    if (!GetBool("overlay.show_stats", false)) return true;
    rex::gpu::IGraphicsSystem* graphics = REX_GRAPHICS();
    if (!graphics) return true;
    const rex::gpu::FrameStats st = graphics->GetFrameStats();
    char buf[96];
    std::snprintf(buf, sizeof(buf), "%.0f FPS  %.1f ms  %s", st.fps, st.frame_time_ms,
                  graphics->GetDriverName().c_str());
    ImDrawList* dl = ImGui::GetForegroundDrawList();
    dl->AddText(ImGui::GetFont(), 13.0f, ImVec2(11.0f, 9.0f), IM_COL32(0, 0, 0, 170), buf);
    dl->AddText(ImGui::GetFont(), 13.0f, ImVec2(10.0f, 8.0f), IM_COL32(255, 255, 255, 200), buf);
    return true;
  }
};

std::unique_ptr<rex::ui::IDialog> CreatePlayerOverlay(rex::ui::IUISystem&) {
  return std::make_unique<PlayerOverlay>();
}

constexpr rex::ui::OverlayConfig kPlayerOverlay = {
    "player",
    {rex::VirtualKey::kF4},
    CreatePlayerOverlay,
};

}  // namespace

rex::Result<void> InitPlayerOverlay(rex::ui::IUISystem& ui) {
  g_ui = &ui;
  g_input = REX_INPUT();
  RefreshComboMask();
  REX_TRY_VOID(ui.AddOverlays(std::span<const rex::ui::OverlayConfig>(&kPlayerOverlay, 1)));
  ui.AddDialog(std::make_unique<StatsDialog>());
  g_stop.store(false);
  g_thread = std::thread(PadThread);
  return rex::Ok();
}

void ShutdownPlayerOverlay() {
  g_stop.store(true);
  if (g_thread.joinable()) g_thread.join();
  g_ui = nullptr;
  g_input = nullptr;
}
