using System;
using System.Collections.Generic;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class RoachTraderSubtitlePreviewTable : TranslationPreviewTable
    {
        public string SubtitleModuleName;

        public RoachTraderSubtitlePreviewTable(
            List<Translation> source = null,
            string subtitleModuleName = "RoachTraderSubtitlePatch"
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
            if (
                TryGetEntry(index, out Translation translation)
                && translation?.Key != null
            )
            {
                try
                {
                    var subtitle = CL_LocalizationManager
                        .GetLocalization("roachtrader", translation.Key);
                    CL_UIManager.ShowSubtitle(subtitle, "<color=#ad8157>");
                }
                catch
                {
                }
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

