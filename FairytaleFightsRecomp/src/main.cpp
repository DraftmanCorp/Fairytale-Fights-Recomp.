// FairytaleFights - ReXGlue Recompiled Project

#include <rex/app/title_app.h>
#include <rex/kernel/guest_memory.h>
#include <rex/kernel/title_runtime.h>
#include <rex/logging/log_category.h>
#include <rex/settings_registry.h>
#include <rex/ui/ui_system.h>

#include "PlayerOverlay.h"
#include "generated/default/FairytaleFights_init.h"

class FairytalefightsApp : public rex::app::TitleApp {
 public:
  FairytalefightsApp() : TitleApp("FairytaleFights", GetRecompiledModule()) {}

 protected:
  rex::Result<void> OnConfigure(rex::SettingsRegistry& settings) override {
    REX_TRY_VOID(TitleApp::OnConfigure(settings));
    // Let the keyboard and mouse act as an Xbox 360 pad on user 0.
    REX_TRY_VOID(settings.SetText(rex::SettingLayer::kTitle, "hid.mnk_mode", "true"));
    REX_TRY_VOID(settings.Register(overlay_settings_));
    return rex::Ok();
  }

  rex::Result<void> OnTitleLaunch(rex::kernel::TitleRuntime& title) override {
    REX_TRY_VOID(TitleApp::OnTitleLaunch(title));
    return rex::Ok();
  }

  rex::Result<void> OnInit() override {
    REX_TRY_VOID(TitleApp::OnInit());
    // Hide the built-in settings overlay: it lists every SDK setting.
    (void)REX_SETTINGS().SetText("ui.bind.settings", "");
    REX_TRY_VOID(InitPlayerOverlay(GetUI()));
    return rex::Ok();
  }

  void OnShutdown() override {
    ShutdownPlayerOverlay();
    TitleApp::OnShutdown();
  }

 private:
  OverlaySettings overlay_settings_;
};

REX_TITLE_APP(FairytalefightsApp)
