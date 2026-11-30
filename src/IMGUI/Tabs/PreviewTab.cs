using System;
using System.Linq;
using System.Collections.Generic;
using BepInEx.Configuration;
using Imui.Core;
using Imui.Controls;
using Imui.Rendering;
using UnityEngine;
using WKLib.API.Input;
using WKLocalizationDebugger.Localization;
using WKLocalizationDebugger.IMGUI.Controls;

namespace WKLocalizationDebugger.IMGUI.Tabs
{
    public class PreviewTab : ITab
    {
        public string TabName { get; set; } = "Preview";

        public string SelectLabel;
        public string PreviewableGroupName;
        public string NonPreviewableGroupName;
        public float SelectLabelWidthScale;
        public List<(string GroupPath, List<Translation> Translations)>
            AllTranslations;
        public LabelGroupDropdown Dropdown;
        public Dictionary<string, TranslationPreviewTable> Tables;
        public TranslationPreviewTable SelectedTable;

        public PreviewTab()
        {
            SelectLabel = "Select translations";
            PreviewableGroupName = "Preview implemented";
            NonPreviewableGroupName = "Preview not implemented";
            SelectLabelWidthScale = 0.4f;
            Dropdown = new LabelGroupDropdown(
                dropdownPlaceholder: "(No translations selected)",
                searchStringPlaceholder: "Search translations",
                noGroupsPlaceholder: "No translations found."
            );
            Tables = [];
        }

        public void Update()
        {
            UpdateAllTranslaions();
            UpdateDropdown();
            UpdateTable();
        }

        public void UpdateAllTranslaions()
        {
            AllTranslations = TranslationManager.Catalog.GetAllTranslations();
        }

        public void UpdateDropdown()
        {
            if (Dropdown is null) return;
            if (AllTranslations is null || AllTranslations.Count == 0)
            {
                Dropdown.SetSource(null);
                return;
            }
            var groupPaths = AllTranslations.Select(g => g.GroupPath).ToList();
            Dropdown.SetSource(
                [..
                    from p in groupPaths
                    group p by GetPreviewGroupName(p) into g
                    select (
                        GroupName: g.Key,
                        Labels: g.Select(p => p).OrderBy(p => p).ToList()
                    )
                ]
            );
        }

        public void UpdateTable() => SelectedTable?.UpdateFilteredIndexes();

        public TranslationPreviewTable GetOrCreateTable(string groupPath)
        {
            if (groupPath is null) return null;
            Tables ??= [];
            if (
                Tables.TryGetValue(
                    groupPath,
                    out TranslationPreviewTable table
                )
                && table != null
            )
            {
                return table;
            }
            table = groupPath switch
            {
                "AnnouncementSubtitles.AnnouncementSubtitles" =>
                    new AnnouncementSubtitlePreviewTable(),
                "Documents.DocumentTexts" =>
                    new DocumentPreviewTable(),
                "MotherSubtitles.MotherSubtitles" =>
                    new MotherSubtitlePreviewTable(),
                "Notes.NoteTexts" =>
                    new NoteTextPreviewTable(),
                "RecordingSubtitles.RecordingSubtitles" =>
                    new RecordingSubtitlePreviewTable(),
                "RoachTraderSubtitles.RoachTraderSubtitles" =>
                    new RoachTraderSubtitlePreviewTable(),
                _ =>
                    new TranslationPreviewTable()
            };
            Tables[groupPath] = table;
            return table;
        }

        public void SetTable(string groupPath)
        {
            SelectedTable = GetOrCreateTable(groupPath);
            if (SelectedTable is null) return;
            var translations = new List<Translation>();
            UpdateAllTranslaions();
            if (AllTranslations != null)
            {
                var groupIndex = AllTranslations
                    .FindIndex(g => g.GroupPath == groupPath);
                if (groupIndex >= 0)
                {
                    translations = AllTranslations[groupIndex].Translations;
                }
            }
            SelectedTable.SetSource(translations);
        }

        public void Draw(ImGui gui)
        {
            gui.AddSpacing();
            DrawDropdown(gui);
            DrawTable(gui);
        }

        public void DrawDropdown(ImGui gui)
        {
            gui.BeginHorizontal();
            var rowHeight = gui.GetRowHeight();
            var labelWidth = gui.GetLayoutWidth() * SelectLabelWidthScale;
            var labelRect = gui.AddLayoutRect(labelWidth, rowHeight);
            gui.Text(SelectLabel, labelRect, false, ImTextOverflow.Ellipsis);
            if (
                Dropdown != null
                && Dropdown.Draw(gui)
                && Dropdown.TryGetSelectedGroupNameAndLabel(
                    out string _,
                    out string groupPath
                )
            )
            {
                SetTable(groupPath);
            }
            gui.EndHorizontal();
        }

        public void DrawTable(ImGui gui) => SelectedTable?.Draw(gui);

        public string GetPreviewGroupName(string groupPath) => groupPath switch
        {
            "AnnouncementSubtitles.AnnouncementSubtitles"
            or "Documents.DocumentTexts"
            or "MotherSubtitles.MotherSubtitles"
            or "Notes.NoteTexts"
            or "RecordingSubtitles.RecordingSubtitles"
            or "RoachTraderSubtitles.RoachTraderSubtitles" =>
                PreviewableGroupName,
            _ =>
                NonPreviewableGroupName
        };
    }
}

