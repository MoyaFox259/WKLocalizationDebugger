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

        public override void Preview(Translation translation, int column)
        {
            if (translation?.Key is null) return;
            var subtitleHud = UnityEngine.Object
                .FindAnyObjectByType<HUD_CustomElement_PsychicCommunication>();
            if (subtitleHud is null) return;
            var subtitle = CL_LocalizationManager
                .GetLocalization("mother", translation.Key);
            subtitleHud.PlaySubtitle(subtitle);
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

