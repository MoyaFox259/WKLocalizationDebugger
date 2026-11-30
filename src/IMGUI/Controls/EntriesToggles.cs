using System;
using System.Linq;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;
using Imui.Rendering;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class EntriesToggles<TEntry>
    {
        public string TitleLabel;
        public string DeselectAllLabel;
        public string SelectAllLabel;
        public string EntryActionLabel;
        public float TitleLabelWidthScale;
        public Dictionary<TEntry, bool> Entries;
        public Func<TEntry, string> EntryLabelGetter;
        public Action<TEntry> EntryAction;

        public EntriesToggles(
            List<TEntry> source = null,
            Func<TEntry, string> entryLabelGetter = null,
            Action<TEntry> entryAction = null,
            string titleLabel = "Select entries",
            string deselectAllLabel = "Deselect All",
            string selectAllLabel = "Select All",
            string entryActionLabel = "Apply"
        )
        {
            TitleLabel = titleLabel;
            DeselectAllLabel = deselectAllLabel;
            SelectAllLabel = selectAllLabel;
            EntryActionLabel = entryActionLabel;
            TitleLabelWidthScale = 0.4f;
            EntryLabelGetter = entryLabelGetter;
            EntryAction = entryAction;
            SetSource(source);
        }

        public void SetSource(List<TEntry> source)
        {
            Entries = source
                ?.Where(e => e != null)
                .ToDictionary(e => e, e => IsEntrySelected(e));
        }

        public List<TEntry> GetSelectedEntries() =>
            Entries?.Where(e => e.Value).Select(e => e.Key).ToList();

        public void DrawHeader(ImGui gui)
        {
            gui.AddSpacing();
            gui.BeginHorizontal();
            var rowWidth = gui.GetLayoutWidth();
            var rowHeight = gui.GetRowHeight();
            var titleWidth = rowWidth * TitleLabelWidthScale;
            var titleRect = gui.AddLayoutRect(titleWidth, rowHeight);
            gui.Text(TitleLabel, titleRect, false, ImTextOverflow.Ellipsis);
            var buttonSpacing = gui.Style.Layout.Spacing;
            var buttonWidth = (rowWidth - titleWidth - buttonSpacing * 2) / 3;
            var buttonRect = gui.AddLayoutRect(buttonWidth, rowHeight);
            if (gui.Button(DeselectAllLabel, buttonRect))
            {
                DeselectAllEntries();
            }
            gui.AddSpacing(buttonSpacing);
            buttonRect = gui.AddLayoutRect(buttonWidth, rowHeight);
            if (gui.Button(SelectAllLabel, buttonRect))
            {
                SelectAllEntries();
            }
            gui.AddSpacing(buttonSpacing);
            buttonRect = gui.AddLayoutRect(buttonWidth, rowHeight);
            if (gui.Button(EntryActionLabel, buttonRect))
            {
                PerformAction();
            }
            gui.EndHorizontal();
        }

        public void DrawToggle(ImGui gui, TEntry entry)
        {
            var isSelected = IsEntrySelected(entry);
            if (gui.Checkbox(ref isSelected, EntryLabelGetter?.Invoke(entry)))
            {
                ToggleEntry(entry);
            }
        }

        public bool IsEntrySelected(TEntry entry) =>
            entry != null
            && Entries != null
            && Entries.ContainsKey(entry)
            && Entries[entry];

        public void ToggleEntry(TEntry entry)
        {
            if (entry is null || Entries is null) return;
            Entries[entry] = !IsEntrySelected(entry);
        }

        public void DeselectAllEntries()
        {
            Entries = Entries?.ToDictionary(e => e.Key, e => false);
        }

        public void SelectAllEntries()
        {
            Entries = Entries?.ToDictionary(e => e.Key, e => true);
        }

        public void PerformAction()
        {
            if (Entries is null || EntryAction is null) return;
            foreach (var entry in Entries)
            {
                if (!entry.Value) continue;
                EntryAction.Invoke(entry.Key);
            }
        }
    }
}

