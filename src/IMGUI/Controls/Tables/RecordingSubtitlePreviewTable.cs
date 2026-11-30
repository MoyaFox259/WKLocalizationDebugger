using System;
using System.Collections.Generic;
using UnityEngine;
using WKLocalizationDebugger.Scanners;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class RecordingSubtitlePreviewTable :
        AnnouncementSubtitlePreviewTable
    {
        public RecordingSubtitlePreviewTable(
            List<Translation> source = null,
            string subtitleModuleName = "RecordingSubtitlePatch",
            string timingModuleName = "RecordingSubtitleTimingPatch",
            string timingFieldName = "RecordingSubtitleTimings"
        )
            : base(
                source,
                subtitleModuleName,
                timingModuleName,
                timingFieldName
            )
        {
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
                && AudioClipScanner.TryGetRadioClip(
                    translation.Key,
                    out AudioClip radioClip
                )
            )
            {
                var audioSource = UnityEngine.Object
                    .FindAnyObjectByType<ENV_Radio>()
                    ?.aud;
                if (audioSource != null)
                {
                    audioSource.clip = radioClip;
                    audioSource.Play();
                }
                else
                {
                    AnnouncementController.instance
                        ?.StartAnnouncement(radioClip, null, true);
                }
                try
                {
                    var subtitle = CL_LocalizationManager
                        .GetLocalization("recordings", translation.Key);
                    CL_UIManager.ShowSubtitle(subtitle);
                }
                catch
                {
                }
            }
        }

        public override bool TryGetAudioLength(string key, out float length)
        {
            if (AudioClipScanner.TryGetRadioClip(key, out AudioClip audio))
            {
                length = audio.length;
                return true;
            }
            length = 0f;
            return false;
        }
    }
}

