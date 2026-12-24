using System;
using System.Collections.Generic;
using WKLocalizationDebugger.Scanners;

namespace WKLocalizationDebugger
{
    public static class ScannerManager
    {
        public static List<IScanner> TranslationScanners
            { get; internal set; } = [];
        public static List<IScanner> PreviewScanners
            { get; internal set; } = [];

        public static void Initialize()
        {
            var catalog = TranslationManager.Catalog;
            TranslationScanners = [
                new VanillaLocalizationScanner(catalog),
                new GamemodeScanner(catalog),
                new LevelScanner(catalog),
                new CosmeticScanner(catalog),
                new TrinketScanner(catalog),
                new PerkScanner(catalog),
                new FacilityUpgradeScanner(catalog),
                new ProgressionUnlockScanner(catalog),
                new AchievementScanner(catalog),
                new ObjectiveScanner(catalog),
                new SessionEventScanner(catalog),
                new ItemScanner(catalog),
                new QuietOSScanner(catalog),
                new UIScanner(catalog),
                new GlobalTextScanner(catalog),
                new CustomLocalizationScanner(catalog)
            ];
            PreviewScanners = [
                new AudioClipScanner()
            ];
        }
    }
}

