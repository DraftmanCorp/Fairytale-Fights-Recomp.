// FairytaleFights - ReXGlue Recompiled Project

#include "generated/default/FairytaleFights_funcs.h"

#include <rex/kernel/memory_view.h>
#include <rex/logging/log_category.h>
#include <rex/memory/mapped_ptr.h>
#include <rex/ppc/hook.h>

#include <bit>
#include <windows.h>

typedef DWORD(WINAPI* XInputSetStateFn)(DWORD dwUserIndex, void* pVibration);

// Sends the motors straight to XInput (slot = user index), next to the SDK path,
// so a rumble the title asks for always reaches an Xbox controller.
static DWORD SendXInputRumble(u32 user, u16 left, u16 right) {
  static XInputSetStateFn set_state = nullptr;
  static bool tried = false;
  if (!tried) {
    tried = true;
    HMODULE lib = LoadLibraryW(L"xinput1_4.dll");
    if (!lib) lib = LoadLibraryW(L"xinput9_1_0.dll");
    if (lib) set_state = reinterpret_cast<XInputSetStateFn>(GetProcAddress(lib, "XInputSetState"));
  }
  if (!set_state) return ~0u;
  struct {
    u16 left;
    u16 right;
  } vib{left, right};
  return set_state(user & 3u, &vib);
}

// Forwards the vibration values the title sends to XamInputSetState (through sub_82A3BED8)
// straight to XInput.
REX_DETOUR(sub_82A3BED8, void, (u32 user, rex::memory::MappedPtr<u8> vib)) {
  if (vib) {
    const u8* p = vib.GetHostPtr();
    u16 left = static_cast<u16>((p[0] << 8) | p[1]);
    u16 right = static_cast<u16>((p[2] << 8) | p[3]);
    SendXInputRumble(user, left, right);
  }
  original(user, vib);
}
