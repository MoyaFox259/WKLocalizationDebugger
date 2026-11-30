using System;
using System.Collections.Generic;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class MotherSubtitlePreviewTable : TranslationPreviewTable
    {
        public string SubtitleModuleName;

        public MotherSubtitlePreviewTable(
            List<Translation> source = null,
            string subtitleModuleName = "MotherSubtitlePatch"
        )
            : base(source)
        {
            SubtitleModuleName = subtitleModuleName;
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
            var subtitleHud = UnityEngine.Object
                .FindAnyObjectByType<HUD_CustomElement_PsychicCommunication>();
            if (
                subtitleHud != null
                && TryGetEntry(index, out Translation translation)
                && translation?.Key != null
            )
            {
                var subtitle = CL_LocalizationManager
                    .GetLocalization("mother", translation.Key);
                subtitleHud.PlaySubtitle(subtitle);
            }
        }

        public void EnableModule()
        {
            WKLocalizationLoaderWrapper.EnableModule("FontAssetPatch");
            WKLocalizationLoaderWrapper.EnableModule(SubtitleModuleName);
        }

        public void DisableModule() =>
            WKLocalizationLoaderWrapper.DisableModule(SubtitleModuleName);
    }
}

