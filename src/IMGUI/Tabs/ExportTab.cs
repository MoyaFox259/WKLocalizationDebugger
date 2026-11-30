using System;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;
using WKLib.API.UI;
using WKLocalizationDebugger.Localization;
using WKLocalizationDebugger.IMGUI.Controls;

namespace WKLocalizationDebugger.IMGUI.Tabs
{
    public class ExportTab : ITab
    {
        public string TabName { get; set; } = "Export";

        public string NoTranslationsPlaceholder;
        public List<TranslationGroup> Groups;
        public EntriesToggles<TranslationGroup> GroupsToggles;

        public ExportTab()
        {
            NoTranslationsPlaceholder = "No translations found.";
            GroupsToggles = new EntriesToggles<TranslationGroup>(
                entryLabelGetter: (g => g.GroupName),
                entryAction: (g => Export(g)),
                titleLabel: "Select translations",
                entryActionLabel: "Export"
            );
        }

        public void Update()
        {
            Groups = TranslationManager.Catalog?.TranslationGroups;
            GroupsToggles?.SetSource(Groups);
        }

        public void Export(TranslationGroup translationGroup) =>
            TranslationManager.Exporter?.ExportTranslationGroup(
                translationGroup,
                ConfigManager.ExportFolderPath?.Value
            );

        public void Draw(ImGui gui)
        {
            UIUtility.DrawConfigEntry(gui, ConfigManager.ExportFolderPath);
            if (Groups is null || Groups.Count == 0)
            {
                DrawNoTranslationsInfo(gui);
                return;
            }
            GroupsToggles.DrawHeader(gui);
            Groups.ForEach(i => GroupsToggles.DrawToggle(gui, i));
        }

        public void DrawNoTranslationsInfo(ImGui gui) =>
            gui.Text(NoTranslationsPlaceholder);
    }
}

