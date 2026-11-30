using System;
using System.Collections.Generic;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class NoteTextPreviewTable : TranslationPreviewTable
    {
        public HandItem_Note ActiveNote;

        public NoteTextPreviewTable(List<Translation> source = null)
            : base(source)
        {
        }

        public override void OnCellSelected(int index, int column)
        {
            if (column == 1)
            {
                WKLocalizationLoaderWrapper.EnableModule("FontAssetPatch");
            }
            var note = GetActiveNote();
            if (
                note != null
                && TryGetEntry(index, out Translation translation)
                && translation != null
            )
            {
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

        public HandItem_Note GetActiveNote()
        {
            if (HandItem_Note.currentActiveNote != null)
            {
                ActiveNote = HandItem_Note.currentActiveNote;
            }
            else
            {
                ActiveNote = UnityEngine.Object
                    .FindAnyObjectByType<HandItem_Note>();
            }
            return ActiveNote;
        }
    }
}

