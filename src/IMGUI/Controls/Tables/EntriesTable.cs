using System;
using System.Linq;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;
using Imui.Rendering;
using UnityEngine;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class EntriesTable<TEntry>
    {
        public string SearchStringPlaceholder;
        public string SearchString;
        public string LastSearchString;
        public bool SkipSearching;
        public int ColumnCount;
        public int SelectedIndex;
        public int SelectedColumn;
        public List<TEntry> Source;
        public List<int> FilteredIndexes;

        public EntriesTable(
            List<TEntry> source,
            int columnCount,
            string searchStringPlaceholder = "Search"
        )
        {
            Source = source;
            ColumnCount = columnCount;
            SearchStringPlaceholder = searchStringPlaceholder;
            Initialize();
        }

        public virtual void Initialize()
        {
            SearchString = "";
            LastSearchString = "";
            SelectedIndex = -1;
            SelectedColumn = -1;
            UpdateFilteredIndexes();
        }

        public virtual void SetSource(List<TEntry> source)
        {
            var selectedIndex = -1;
            if (
                source != null
                && source.Count > 0
                && TryGetEntry(SelectedIndex, out TEntry selectedEntry)
            )
            {
                selectedIndex =
                    source.FindIndex(e => object.Equals(e, selectedEntry));
            }
            SelectedIndex = selectedIndex;
            Source = source;
            UpdateFilteredIndexes();
        }

        public virtual void UpdateFilteredIndexes()
        {
            if (Source is null || Source.Count == 0)
            {
                FilteredIndexes = [];
                SkipSearching = true;
                return;
            }
            SkipSearching = string.IsNullOrWhiteSpace(LastSearchString);
            var filteredIndexes = new List<int>();
            for (var index = 0; index < Source.Count; index++)
            {
                if (SkipSearching || IsIndexMatchingSearch(index))
                {
                    filteredIndexes.Add(index);
                }
            }
            FilteredIndexes = filteredIndexes;
        }

        public virtual bool IsIndexMatchingSearch(int index)
        {
            for (var column = 0; column < ColumnCount; column++)
            {
                var text = GetCellColoredText(index, column).Text;
                if (
                    text != null
                    && text.Contains(
                        LastSearchString,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                {
                    return true;
                }
            }
            return false;
        }

        public virtual bool TryGetEntry(int index, out TEntry entry)
        {
            if (Source is null || index < 0 || index >= Source.Count)
            {
                entry = default(TEntry);
                return false;
            }
            entry = Source[index];
            return true;
        }

        public virtual void Draw(ImGui gui)
        {
            DrawInfo(gui);
            DrawSearchBar(gui);
            DrawTable(gui);
        }

        public virtual void DrawInfo(ImGui gui)
        {
            var totalCount = Source?.Count ?? 0;
            var totalText = $"Entry count: {totalCount}";
            if (!SkipSearching)
            {
                var matchCount = FilteredIndexes?.Count ?? 0;
                totalText += $", Match count: {matchCount}";
            }
            gui.Text(totalText);
            gui.Text($"Selected cell: ({SelectedIndex}, {SelectedColumn})");
        }

        public virtual void DrawSearchBar(ImGui gui)
        {
            if (
                gui.IMETextEdit(ref SearchString, SearchStringPlaceholder)
                && SearchString != null
            )
            {
                LastSearchString = SearchString.Trim().ToLower();
                UpdateFilteredIndexes();
            }
        }

        public virtual void DrawTable(ImGui gui)
        {
            if (FilteredIndexes is null || FilteredIndexes.Count == 0)
            {
                DrawNoEntriesInfo(gui);
                return;
            }
            gui.BeginTable(ColumnCount, flags: ImTableFlag.ResizableColumns);
            var textSettings =
                ImText.GetTextSettings(gui, true, ImTextOverflow.Overflow);
            foreach (var index in FilteredIndexes)
            {
                gui.TableNextRow();
                for (var column = 0; column < ColumnCount; column++)
                {
                    gui.TableNextColumn();
                    DrawCell(gui, index, column, textSettings);
                }
            }
            gui.EndTable();
        }

        public virtual void DrawNoEntriesInfo(ImGui gui)
        {
            gui.Text("No entries found.");
        }

        public virtual void DrawCell(
            ImGui gui,
            int index,
            int column,
            ImTextSettings textSettings
        )
        {
            var coloredText = GetCellColoredText(index, column);
            if (
                gui.ClickableText(
                    coloredText.Text,
                    textSettings,
                    coloredText.Color,
                    clipClickableAreaWidth: false
                )
            )
            {
                SelectCell(index, column);
            }
            if (gui.ShouldShowTooltipAtLastControl())
            {
                var coloredTooltipTexts =
                    GetCellColoredTooltipTexts(index, column);
                if (
                    coloredTooltipTexts != null
                    && coloredTooltipTexts.Count > 0
                )
                {
                    gui.Tooltip(coloredTooltipTexts);
                }
            }
        }

        public virtual void SelectCell(int index, int column)
        {
            SelectedIndex = index;
            SelectedColumn = column;
            if (
                Source != null
                && SelectedIndex >= 0
                && SelectedIndex < Source.Count
                && SelectedColumn >= 0
                && SelectedColumn < ColumnCount
            )
            {
                OnCellSelected(SelectedIndex, SelectedColumn);
            }
        }

        public virtual void OnCellSelected(int index, int column)
        {
        }

        public virtual (string Text, Color32 Color) GetCellColoredText(
            int index,
            int column
        )
        {
            return ($"Idx: {index}, Col: {column}", ColorPalette.White);
        }

        public virtual List<(string Text, Color32 Color)>
            GetCellColoredTooltipTexts(
            int index,
            int column
        )
        {
            return [($"Idx: {index}, Col: {column}", ColorPalette.White)];
        }
    }
}

