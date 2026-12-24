using System;
using System.Collections.Generic;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class NoteTextPreviewTable : TranslationPreviewTable
    {
        public NoteTextPreviewTable(List<Translation> source = null)
            : base(source)
        {
        }

        public override void Preview(Translation translation, int column)
        {
            if (translation is null) return;
            var note = HandItem_Note.currentActiveNote
                ?? UnityEngine.Object.FindAnyObjectByType<HandItem_Note>();
            if (note is null) return;
            var text = column switch
            {
                0 =>
                    translation.OriginalText ?? translation.TranslatedText,
                1 =>
                    translation.TranslatedText ?? translation.OriginalText,
                _ => null
            };
            note.text.text = DarkMachineFunctions
                .ProcessText(text)
                .TrimStart();
        }
    }
}

