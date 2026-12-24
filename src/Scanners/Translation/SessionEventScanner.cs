using System;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.Scanners
{
    public class SessionEventScanner : TranslationScanner
    {
        public SessionEventScanner(TranslationCatalog catalog) : base(catalog)
        {
        }

        public override void Scan()
        {
            var database = GetFullAssetDatabase();
            database?.sessionEvents?.ForEach(i => HandleSessionEvent(i));
        }

        public void HandleSessionEvent(SessionEvent sessionEvent)
        {
            if (sessionEvent is null) return;
            sessionEvent.modules?.ForEach(i => HandleSessionEventModule(i));
        }

        public void HandleSessionEventModule(
            SessionEventModule sessionEventModule
        )
        {
            if (sessionEventModule is SessionEventModule_TextEvent te)
            {
                if (!te.randomLines)
                {
                    RegisterOriginalText(
                        "TextScrawls",
                        "ScrawlTextTemplates",
                        te.playScrawl
                    );
                    return;
                }
                RegisterOriginalTexts(
                    "TextScrawls",
                    "ScrawlTextTemplates",
                    te.lines
                );
                return;
            }
            if (sessionEventModule is SessionEventModule_PrintToConsole pc)
            {
                RegisterOriginalTexts(
                    "CommandConsole",
                    "LogMessageTemplates",
                    pc.consoleMessages
                );
                return;
            }
            // if (sessionEventModule is SessionEventModule_PsychicMessage pm)
            // {
            //     RegisterOriginalTexts(
            //         "MotherSubtitles",
            //         "MotherSubtitles",
            //         pm.text
            //     );
            //     return;
            // }
            if (sessionEventModule is SessionEventModule_ModuleSequencer ms)
            {
                ms.sequenceEvents
                    ?.ForEach(i => HandleSessionEventModuleSequence(i));
                return;
            }
            if (
                sessionEventModule is
                    SessionEventModule_AddModuleAfterTrigger am
            )
            {
                am.modules?.ForEach(i => HandleSessionEventModule(i));
                return;
            }
            if (
                sessionEventModule is
                    SessionEventModule_CameraDirectionCheck cc
            )
            {
                cc.modulesOnCheck?.ForEach(i => HandleSessionEventModule(i));
            }
        }

        public void HandleSessionEventModuleSequence(
            SessionEventModule_ModuleSequencer.SequenceEvent moduleSequence
        )
        {
            if (moduleSequence is null) return;
            moduleSequence.modules?.ForEach(i => HandleSessionEventModule(i));
        }
    }
}

