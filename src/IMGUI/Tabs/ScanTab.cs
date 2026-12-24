using System;
using System.Linq;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;
using WKLocalizationDebugger.Scanners;
using WKLocalizationDebugger.IMGUI.Controls;

namespace WKLocalizationDebugger.IMGUI.Tabs
{
    public class ScanTab : ITab
    {
        public string TabName { get; set; } = "Scan";

        public string TranslationSectionTitle;
        public string PreviewSectionTitle;
        public List<IScanner> TranslationScanners;
        public List<IScanner> PreviewScanners;
        public EntriesToggles<IScanner> ScannersToggles;

        public ScanTab()
        {
            TranslationSectionTitle = "Texts";
            PreviewSectionTitle = "Audio Clips";
            ScannersToggles = new EntriesToggles<IScanner>(
                entryLabelGetter: (s => GetScannerLabel(s)),
                entryAction: (s => s.Scan()),
                titleLabel: "Select scanning targets",
                entryActionLabel: "Scan"
            );
        }

        public void Update()
        {
            TranslationScanners = ScannerManager.TranslationScanners ?? [];
            PreviewScanners = ScannerManager.PreviewScanners ?? [];
            var scanners =
                TranslationScanners.Concat(PreviewScanners).ToList();
            ScannersToggles?.SetSource(scanners);
        }

        public void Draw(ImGui gui)
        {
            ScannersToggles?.DrawHeader(gui);
            DrawSection(gui, TranslationSectionTitle, TranslationScanners);
            DrawSection(gui, PreviewSectionTitle, PreviewScanners);
        }

        public void DrawSection(
            ImGui gui,
            string sectionTitle,
            List<IScanner> scanners
        )
        {
            gui.AddSpacing();
            gui.Separator(sectionTitle);
            scanners?.ForEach(i => ScannersToggles?.DrawToggle(gui, i));
        }

        public string GetScannerLabel(IScanner scanner) => scanner switch
        {
            VanillaLocalizationScanner vl => "Vanilla Localizations",
            GamemodeScanner gm => "Gamemodes",
            LevelScanner ln => "Levels",
            CosmeticScanner cs => "Cosmetics",
            TrinketScanner tb => "Trinkets/Bindings",
            PerkScanner pk => "Perks",
            FacilityUpgradeScanner up => "Facility Upgrades",
            ProgressionUnlockScanner ul => "Progression Unlocks",
            AchievementScanner ac => "Achievements",
            ObjectiveScanner ob => "Objectives",
            SessionEventScanner se => "Session Events",
            ItemScanner it => "Items",
            QuietOSScanner os => "QuietOS",
            UIScanner ui => "UI",
            GlobalTextScanner gt => "Global Texts",
            CustomLocalizationScanner cl =>
                "Custom Localizations (from WKLocalizationLoader)",
            AudioClipScanner ad => "Audio Clips",
            _ => scanner?.GetType().Name
        };
    }
}

