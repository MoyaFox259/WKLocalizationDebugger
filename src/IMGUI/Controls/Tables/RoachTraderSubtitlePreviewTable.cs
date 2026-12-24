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

        public override void Preview(Translation translation, int column)
        {
            if (translation?.Key != null)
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

        public override void DisableTranslation() =>
            WKLocalizationLoaderWrapper.DisableModule(SubtitleModuleName);

        public override void EnableTranslation()
        {
            base.EnableTranslation();
            WKLocalizationLoaderWrapper.EnableModule(SubtitleModuleName);
        }
    }
}

