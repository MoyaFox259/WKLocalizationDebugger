using System;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.Scanners
{
    public class ProgressionUnlockScanner : TranslationScanner
    {
        public ProgressionUnlockScanner(TranslationCatalog catalog)
            : base(catalog)
        {
        }

        public override void Scan()
        {
            CL_ProgressionManager
                .GetUnlockList()
                ?.ForEach(i => HandleProgressionUnlock(i));
        }

        public void HandleProgressionUnlock(ProgressionUnlock unlock)
        {
            if (unlock is null) return;
            if (!unlock.showDetailsIfLocked)
            {
                RegisterOriginalText(
                    "ProgressionUnlocks",
                    "LogbookLockedTitles",
                    unlock.isLockedDesc
                );
            }
            RegisterOriginalText(
                "ProgressionUnlocks",
                "LogbookUnlockedTitles",
                unlock.unlockLogDescription
            );
            RegisterOriginalText(
                "ProgressionUnlocks",
                "LogbookUnlockedDescriptions",
                unlock.isUnlockedDesc
            );
            RegisterOriginalText(
                "ProgressionUnlocks",
                "UnlockPopupTitles",
                unlock.unlockTitle
            );
            RegisterOriginalText(
                "ProgressionUnlocks",
                "UnlockPopupDescriptions",
                unlock.unlockDescription
            );
            RegisterOriginalText(
                "ProgressionUnlocks",
                "UnlockHints",
                unlock.unlockHint
            );
            if (!unlock.showProgression) return;
            RegisterOriginalText(
                "ProgressionUnlocks",
                "UnlockProgressTextTemplates",
                unlock.id,
                "Progress: {current}/{required} " + unlock.progressionString
            );
        }
    }
}

