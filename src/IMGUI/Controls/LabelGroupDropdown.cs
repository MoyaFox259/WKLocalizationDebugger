using System;
using System.Collections.Generic;
using Imui.Core;
using Imui.Controls;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class LabelGroupDropdown
    {
        public string DropdownPlaceholder;
        public string SearchStringPlaceholder;
        public string NoGroupsPlaceholder;
        public string FoldoutTitleTemplate;
        public string SearchString;
        public string LastSearchString;
        public int SelectedGroupIndex;
        public int SelectedLabelIndex;
        public List<(string GroupName, List<string> Labels)> Source;
        public List<(int GroupIndex, List<int> LabelIndexes)> FilteredIndexes;
        public Dictionary<int, bool> Foldouts;

        public LabelGroupDropdown(
            List<(string GroupName, List<string> Labels)> source = null,
            string dropdownPlaceholder = "Select",
            string searchStringPlaceholder = "Search",
            string noGroupsPlaceholder = "No groups found.",
            string foldoutTitleTemplate = "{groupName} ({count})"
        )
        {
            Source = source;
            DropdownPlaceholder = dropdownPlaceholder;
            SearchStringPlaceholder = searchStringPlaceholder;
            NoGroupsPlaceholder = noGroupsPlaceholder;
            FoldoutTitleTemplate = foldoutTitleTemplate;
            Initialize();
        }

        public virtual void Initialize()
        {
            SearchString = "";
            LastSearchString = "";
            SelectedGroupIndex = -1;
            SelectedLabelIndex = -1;
            UpdateFilteredIndexes();
        }

        public virtual void SetSource(
            List<(string GroupName, List<string> Labels)> source
        )
        {
            var selectedGroupIndex = -1;
            var selectedLabelIndex = -1;
            if (
                source != null
                && source.Count > 0
                && TryGetSelectedGroupNameAndLabel(
                    out string selectedGroupName,
                    out string selectedLabel
                )
            )
            {
                for (
                    var groupIndex = 0;
                    groupIndex < source.Count;
                    groupIndex++
                )
                {
                    var labelGroup = source[groupIndex];
                    if (labelGroup.GroupName != selectedGroupName) continue;
                    var labels = labelGroup.Labels ?? [];
                    var labelIndex = labels.FindIndex(s => s == selectedLabel);
                    if (labelIndex < 0) continue;
                    selectedGroupIndex = groupIndex;
                    selectedLabelIndex = labelIndex;
                    break;
                }
            }
            SelectedGroupIndex = selectedGroupIndex;
            SelectedLabelIndex = selectedLabelIndex;
            Source = source;
            UpdateFilteredIndexes();
        }

        public virtual void UpdateFilteredIndexes()
        {
            if (Source is null || Source.Count == 0)
            {
                FilteredIndexes = [];
                return;
            }
            var skipSearching = string.IsNullOrWhiteSpace(LastSearchString);
            var filteredIndexes =
                new List<(int GroupIndex, List<int> LabelIndexes)>();
            for (var groupIndex = 0; groupIndex < Source.Count; groupIndex++)
            {
                var labels = Source[groupIndex].Labels ?? [];
                var labelIndexes = new List<int>();
                for (
                    var labelIndex = 0;
                    labelIndex < labels.Count;
                    labelIndex++
                )
                {
                    if (skipSearching)
                    {
                        labelIndexes.Add(labelIndex);
                        continue;
                    }
                    var label = labels[labelIndex];
                    if (
                        label != null
                        && label.Contains(
                            LastSearchString,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    {
                        labelIndexes.Add(labelIndex);
                    }
                }
                filteredIndexes.Add((groupIndex, labelIndexes));
            }
            FilteredIndexes = filteredIndexes;
        }

        public virtual bool TryGetGroup(
            int groupIndex,
            out (string GroupName, List<string> Labels) labelGroup
        )
        {
            if (Source is null || groupIndex < 0 || groupIndex >= Source.Count)
            {
                labelGroup = (null, null);
                return false;
            }
            labelGroup = Source[groupIndex];
            return true;
        }

        public virtual bool TryGetLabel(
            List<string> labels,
            int labelIndex,
            out string label
        )
        {
            if (labels is null || labelIndex < 0 || labelIndex >= labels.Count)
            {
                label = null;
                return false;
            }
            label = labels[labelIndex];
            return true;
        }

        public virtual bool TryGetGroupNameAndLabel(
            int groupIndex,
            int labelIndex,
            out string groupName,
            out string label
        )
        {
            if (
                TryGetGroup(
                    groupIndex,
                    out (string GroupName, List<string> Labels) labelGroup
                )
                && TryGetLabel(labelGroup.Labels, labelIndex, out label)
            )
            {
                groupName = labelGroup.GroupName;
                return true;
            }
            groupName = null;
            label = null;
            return false;
        }

        public virtual bool TryGetSelectedGroupNameAndLabel(
            out string selectedGroupName,
            out string selectedLabel
        )
            => TryGetGroupNameAndLabel(
                SelectedGroupIndex,
                SelectedLabelIndex,
                out selectedGroupName,
                out selectedLabel
            );

        public virtual bool Draw(ImGui gui)
        {
            var isSelected = false;
            if (
                !TryGetSelectedGroupNameAndLabel(
                    out string _,
                    out string selectedLabel
                )
            )
            {
                selectedLabel = DropdownPlaceholder;
            }
            if (gui.BeginDropdown(selectedLabel))
            {
                DrawSearchBar(gui);
                if (FilteredIndexes is null || FilteredIndexes.Count == 0)
                {
                    DrawNoGroupsInfo(gui);
                }
                else
                {
                    foreach (var indexGroup in FilteredIndexes)
                    {
                        isSelected |= DrawFoldout(
                            gui,
                            indexGroup.GroupIndex,
                            indexGroup.LabelIndexes
                        );
                    }
                }
                gui.EndDropdown();
            }
            return isSelected;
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

        public virtual void DrawNoGroupsInfo(ImGui gui)
        {
            gui.Text(NoGroupsPlaceholder);
        }

        public virtual bool DrawFoldout(
            ImGui gui,
            int groupIndex,
            List<int> labelIndexes
        )
        {
            if (
                !TryGetGroup(
                    groupIndex,
                    out (string GroupName, List<string> Labels) labelGroup
                )
            )
            {
                return false;
            }
            labelIndexes ??= [];
            var groupName = labelGroup.GroupName ?? "";
            var titleTemplate = FoldoutTitleTemplate
                ?? "{groupName} ({count})";
            var foldoutTitle = titleTemplate
                .Replace("{groupName}", groupName)
                .Replace("{count}", labelIndexes.Count.ToString());
            var isOpen = gui.BeginFoldout(
                foldoutTitle,
                defaultOpen: IsFoldoutOpen(groupIndex)
            );
            UpdateFoldout(groupIndex, isOpen);
            if (!isOpen) return false;
            var isSelected = false;
            var labels = labelGroup.Labels;
            var isGroupSelected = groupIndex == SelectedGroupIndex;
            foreach (var labelIndex in labelIndexes)
            {
                if (
                    TryGetLabel(labels, labelIndex, out string label)
                    && gui.Menu(
                        label,
                        isGroupSelected && labelIndex == SelectedLabelIndex
                    )
                )
                {
                    SelectedGroupIndex = groupIndex;
                    SelectedLabelIndex = labelIndex;
                    isSelected = true;
                    gui.CloseDropdown();
                }
            }
            gui.EndFoldout();
            return isSelected;
        }

        public virtual bool IsFoldoutOpen(int groupIndex) =>
            Foldouts != null
            && Foldouts.ContainsKey(groupIndex)
            && Foldouts[groupIndex];

        public virtual void UpdateFoldout(int groupIndex, bool isOpen)
        {
            Foldouts ??= [];
            Foldouts[groupIndex] = isOpen;
        }
    }
}

