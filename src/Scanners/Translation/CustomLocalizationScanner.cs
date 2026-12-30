using System;
using System.Reflection;
using System.Collections.Generic;
using Newtonsoft.Json;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.Scanners
{
    public class CustomLocalizationScanner : TranslationScanner
    {
        public CustomLocalizationScanner(TranslationCatalog catalog)
            : base(catalog)
        {
        }

        public override void Scan()
        {
            ScanModule("AchievementPatch", "Achievements");
            ScanModule("AnnouncementSubtitlePatch", "AnnouncementSubtitles");
            ScanModule("ClosedCaptionSubtitlePatch", "ClosedCaptionSubtitles");
            ScanModule("CosmeticPatch", "Cosmetics");
            ScanModule("DeathTextPatch", "DeathTexts");
            ScanModule("DocumentPatch", "Documents");
            ScanModule("FacilityUpgradePatch", "FacilityUpgrades");
            ScanModule("GamemodePatch", "Gamemodes");
            ScanModule("GameplayTextPatch", "GameplayTexts");
            ScanModule("ItemPatch", "Items");
            ScanModule("LocationNamePatch", "LocationNames");
            ScanModule("MainMenuPatch", "MainMenu");
            ScanModule("MotherSubtitlePatch", "MotherSubtitles");
            ScanModule("NotePatch", "Notes");
            ScanModule("ObjectivePatch", "Objectives");
            ScanModule("PerkPatch", "Perks");
            ScanModule("ProgressionUnlockPatch", "ProgressionUnlocks");
            ScanModule("QuietOSPatch", "QuietOS");
            ScanModule("RecordingSubtitlePatch", "RecordingSubtitles");
            ScanModule("RoachTraderSubtitlePatch", "RoachTraderSubtitles");
            ScanModule("ScoreScreenPatch", "ScoreScreen");
            ScanModule("StaticTextPatch", "StaticTexts");
            ScanModule("TextScrawlPatch", "TextScrawls");
            ScanModule("TrinketPatch", "Trinkets");
        }

        public void ScanModule(string moduleName, string groupName)
        {
            if (
                WKLocalizationLoaderWrapper.TryGetModuleClass(
                    moduleName,
                    out Type moduleClass
                )
            )
            {
                ScanType(moduleClass, groupName);
            }
        }

        public void ScanType(Type type, string groupName)
        {
            if (type is null) return;
            var fieldFlags = BindingFlags.Public
                | BindingFlags.Static
                | BindingFlags.FlattenHierarchy;
            var staticFields = type.GetFields(fieldFlags);
            if (staticFields is null) return;
            Array.ForEach(staticFields, i => HandleStaticField(i, groupName));
        }

        public void HandleStaticField(
            FieldInfo field,
            string groupName
        )
        {
            if (field is null) return;
            var jsonIgnoreAttribute =
                field.GetCustomAttribute<JsonIgnoreAttribute>();
            if (jsonIgnoreAttribute != null) return;
            var jsonPropertyAttribute =
                field.GetCustomAttribute<JsonPropertyAttribute>();
            if (jsonPropertyAttribute is null) return;
            var subgroupName = field.Name;
            var fieldType = field.FieldType;
            if (fieldType == typeof(string))
            {
                RegisterTranslatedText(
                    groupName,
                    subgroupName,
                    field.GetValue(null) as string
                );
                return;
            }
            if (fieldType == typeof(Dictionary<string, string>))
            {
                RegisterTranslatedTexts(
                    groupName,
                    subgroupName,
                    field.GetValue(null) as Dictionary<string, string>
                );
                return;
            }
            if (fieldType.Name == "TemplateTranslations")
            {
                var templateTranslations = field.GetValue(null);
                var textTranslationsField = fieldType.GetField(
                    "_textTranslations",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );
                RegisterTranslatedTexts(
                    groupName,
                    subgroupName,
                    textTranslationsField.GetValue(templateTranslations)
                        as Dictionary<string, string>
                );
            }
        }

        public void RegisterTranslatedText(
            string groupName,
            string subgroupName,
            string translatedText
        )
        {
            if (translatedText is null) return;
            RegisterTranslatedText(
                groupName,
                subgroupName,
                null,
                translatedText
            );
        }

        public void RegisterTranslatedTexts(
            string groupName,
            string subgroupName,
            Dictionary<string, string> translatedTexts
        )
        {
            if (translatedTexts is null || translatedTexts.Count == 0) return;
            foreach (var translatedText in translatedTexts)
            {
                RegisterTranslatedText(
                    groupName,
                    subgroupName,
                    translatedText.Key,
                    translatedText.Value
                );
            }
        }
    }
}

