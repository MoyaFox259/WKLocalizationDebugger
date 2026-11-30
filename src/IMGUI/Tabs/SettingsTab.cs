using System;
using Imui.Core;
using Imui.Controls;
using WKLib.API.UI;
using WKLocalizationDebugger.IMGUI.Controls;

namespace WKLocalizationDebugger.IMGUI.Tabs
{
    public class SettingsTab : ITab
    {
        public string TabName { get; set; } = "Settings";

        public void Update()
        {
        }

        public void Draw(ImGui gui)
        {
            gui.Separator("UI.Window");
            UIUtility.DrawConfigEntry(gui, ConfigManager.ToggleWindowKey);
            gui.Separator("UI.TextSize");
            TextSizeSlider.Draw(gui);
            gui.Separator("UI.Font");
            UIUtility.DrawConfigEntry(gui, ConfigManager.FontFilePath);
            UIUtility.DrawConfigEntry(gui, ConfigManager.FontSampleSize);
            FontLoadControls.Draw(gui);
            gui.Separator("Translation.Export");
            UIUtility.DrawConfigEntry(gui, ConfigManager.ExportFolderPath);
            gui.Separator("Translation.Preview");
            UIUtility.DrawConfigEntry(gui, ConfigManager.PreviewPreviousKey);
            UIUtility.DrawConfigEntry(gui, ConfigManager.PreviewNextKey);
            UIUtility.DrawConfigEntry(gui, ConfigManager.ToggleTranslationKey);
        }
    }
}

