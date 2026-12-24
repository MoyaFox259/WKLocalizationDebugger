using System;
using System.Linq;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;
using UnityEngine;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class TranslationPreviewTable : EntriesTable<Translation>
    {
        public string NoLinesPlaceholder;

        public TranslationPreviewTable(
            List<Translation> source = null,
            string searchStringPlaceholder = "Search lines",
            string noLinesPlaceholder = "No lines found."
        )
            : base(source, 2, searchStringPlaceholder)
        {
            NoLinesPlaceholder = noLinesPlaceholder;
        }

        public override void Initialize()
        {
            base.Initialize();
            SelectedColumn = 0;
        }

        public override bool IsIndexMatchingSearch(int index)
        {
            if (
                TryGetEntry(index, out Translation translation)
                && translation != null
            )
            {
                var texts = new List<string>()
                {
                    translation.Key,
                    translation.OriginalText,
                    translation.TranslatedText
                };
                return texts.Any(
                    t => (
                        t != null
                        && t.Contains(
                            LastSearchString,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                );
            }
            return false;
        }

        public override void DrawInfo(ImGui gui)
        {
        }

        public override void DrawNoEntriesInfo(ImGui gui) =>
            gui.Text(NoLinesPlaceholder);

        public void SelectAboveCell()
        {
            if (FilteredIndexes is null || FilteredIndexes.Count == 0) return;
            var aboveRow =
                FilteredIndexes.FindLastIndex(e => e < SelectedIndex);
            if (aboveRow < 0)
            {
                aboveRow = FilteredIndexes.Count - 1;
            }
            var aboveIndex = FilteredIndexes[aboveRow];
            SelectCell(aboveIndex, SelectedColumn);
        }

        public void SelectBelowCell()
        {
            if (FilteredIndexes is null || FilteredIndexes.Count == 0) return;
            var belowRow = FilteredIndexes.FindIndex(e => e > SelectedIndex);
            if (belowRow < 0)
            {
                belowRow = 0;
            }
            var belowIndex = FilteredIndexes[belowRow];
            SelectCell(belowIndex, SelectedColumn);
        }

        public void ToggleTranslation() =>
            SelectCell(SelectedIndex, SelectedColumn < 1 ? 1 : 0);

        public override void OnCellSelected(int index, int column)
        {
            switch (column)
            {
                case 0:
                    DisableTranslation();
                    break;
                case 1:
                    EnableTranslation();
                    break;
                default:
                    break;
            }
            if (TryGetEntry(index, out Translation translation))
            {
                Preview(translation, column);
            }
        }

        public virtual void DisableTranslation()
        {
        }

        public virtual void EnableTranslation()
        {
            WKLocalizationLoaderWrapper.EnableModule("FontAssetPatch");
        }

        public virtual void Preview(Translation translation, int column)
        {
        }

        public override (string Text, Color32 Color) GetCellColoredText(
            int index,
            int column
        )
        {
            string text = null;
            if (
                TryGetEntry(index, out Translation translation)
                && translation != null
            )
            {
                text = column switch
                {
                    0 => translation.OriginalText,
                    1 => translation.TranslatedText,
                    _ => null
                };
            }
            return (text, ColorPalette.White);
        }

        public override List<(string Text, Color32 Color)>
            GetCellColoredTooltipTexts(
            int index,
            int column
        )
        {
            if (
                TryGetEntry(index, out Translation translation)
                && translation?.Key != null
            )
            {
                return [(translation.Key, ColorPalette.CornflowerBlue)];
            }
            return null;
        }
    }
}

