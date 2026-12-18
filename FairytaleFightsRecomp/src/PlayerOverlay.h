#pragma once

#include <rex/result.h>
#include <rex/setting.h>

#include <string>

namespace rex::ui {
class IUISystem;
}

// Impostazioni del progetto per l'overlay del giocatore.
class OverlaySettings final : public rex::SettingOwner {
 public:
  OverlaySettings() : SettingOwner("overlay") {}

  REX_SETTING(std::string, pad_combo, "L3+R3",
              "Controller buttons that open the player overlay, for example L3+R3");
  REX_SETTING(bool, show_stats, false,
              "Show FPS and graphics driver at the top of the screen");
};

// Aggiunge l'overlay "player" e avvia il controllo della combinazione controller.
rex::Result<void> InitPlayerOverlay(rex::ui::IUISystem& ui);

// Ferma il controllo della combinazione controller.
void ShutdownPlayerOverlay();
