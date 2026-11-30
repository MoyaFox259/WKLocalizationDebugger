using System;
using System.Linq;
using System.Reflection;
using System.Globalization;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using WKLocalizationDebugger.Scanners;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class AnnouncementSubtitlePreviewTable : TranslationPreviewTable
    {
        public string SubtitleModuleName;
        public string TimingModuleName;
        public string TimingFieldName;
        public readonly static Regex DelayRegex = new Regex(
            @"<delay\s*=\s*([+-]?\d*\.?\d+)>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        public AnnouncementSubtitlePreviewTable(
            List<Translation> source = null,
            string subtitleModuleName = "AnnouncementSubtitlePatch",
            string timingModuleName = "AnnouncementSubtitleTimingPatch",
            string timingFieldName = "AnnouncementSubtitleTimings"
        )
            : base(source)
        {
            SubtitleModuleName = subtitleModuleName;
            TimingModuleName = timingModuleName;
            TimingFieldName = timingFieldName;
        }

        public override void OnCellSelected(int index, int column)
        {
            if (column == 0)
            {
                DisableModule();
            }
            else if (column == 1)
            {
                EnableModule();
            }
            if (
                TryGetEntry(index, out Translation translation)
                && translation?.Key != null
                && AudioClipScanner.TryGetAudioClip(
                    translation.Key,
                    out AudioClip announcementClip
                )
            )
            {
                AnnouncementController.instance
                    ?.StartAnnouncement(announcementClip, null, true);
            }
        }

        public void EnableModule()
        {
            WKLocalizationLoaderWrapper.EnableModule("FontAssetPatch");
            WKLocalizationLoaderWrapper.EnableModule(SubtitleModuleName);
            WKLocalizationLoaderWrapper.EnableModule(TimingModuleName);
        }

        public void DisableModule()
        {
            WKLocalizationLoaderWrapper.DisableModule(SubtitleModuleName);
            WKLocalizationLoaderWrapper.DisableModule(TimingModuleName);
        }

        public override List<(string Text, Color32 Color)>
            GetCellColoredTooltipTexts(
            int index,
            int column
        )
        {
            if (
                !TryGetEntry(index, out Translation translation)
                || translation?.Key is null
            )
            {
                return null;
            }
            var key = translation.Key;
            var subtitle = column switch
            {
                0 => translation.OriginalText,
                1 => translation.TranslatedText,
                _ => ""
            };
            var coloredTexts = new List<(string Text, Color32 Color)>();
            coloredTexts.Add((key, ColorPalette.CornflowerBlue));
            if (TryGetAudioLength(key, out float audioLength))
            {
                var text = $"Audio Length: {audioLength:F3}s";
                coloredTexts.Add((text, ColorPalette.LightGreen));
            }
            if (
                column == 1
                && TryGetCustomSubtitleLength(key, out float subtitleLength)
            )
            {
                var text = $"Custom Subtitle Length: {subtitleLength:F3}s";
                coloredTexts.Add((text, ColorPalette.Gold));
            }
            else
            {
                subtitleLength = GetSubtitleLength(subtitle);
                var text = $"Subtitle Length: {subtitleLength:F3}s";
                coloredTexts.Add((text, ColorPalette.Gold));
            }
            return coloredTexts;
        }

        public virtual bool TryGetAudioLength(string key, out float length)
        {
            if (AudioClipScanner.TryGetAudioClip(key, out AudioClip audio))
            {
                length = audio.length;
                return true;
            }
            length = 0f;
            return false;
        }

        public float GetSubtitleLength(string subtitle)
        {
            if (subtitle is null) return 0f;
            subtitle = subtitle.Replace("<br>", "");
            var length = subtitle.Length * 0.1f + 0.8f;
            var match = DelayRegex.Match(subtitle);
            while (match.Success)
            {
                if (
                    float.TryParse(
                        match.Groups[1].Value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out var delay
                    )
                )
                {
                    length += delay;
                }
                length -= match.Length * 0.1f;
                match = match.NextMatch();
            }
            return length;
        }

        public bool TryGetCustomSubtitleLength(string key, out float length)
        {
            if (
                key != null
                && WKLocalizationLoaderWrapper.TryGetModuleClassField(
                    TimingModuleName,
                    TimingFieldName,
                    out FieldInfo timingsField
                )
                && timingsField?.FieldType ==
                    typeof(Dictionary<string, List<float>>)
            )
            {
                var subtitleTimings = timingsField.GetValue(null)
                    as Dictionary<string, List<float>>;
                if (
                    subtitleTimings != null
                    && subtitleTimings.TryGetValue(
                        key,
                        out List<float> lineTimings
                    )
                    && lineTimings != null
                    && lineTimings.Count > 0
                )
                {
                    length = lineTimings.Max(t => t);
                    return true;
                }
            }
            length = 0f;
            return false;
        }
    }
}

