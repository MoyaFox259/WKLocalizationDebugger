using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using DarkMachine.UI;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public class DocumentPreviewTable : TranslationPreviewTable
    {
        public DocumentPreviewTable(List<Translation> source = null)
            : base(source)
        {
        }

        public override void OnCellSelected(int index, int column)
        {
            if (column == 1)
            {
                WKLocalizationLoaderWrapper.EnableModule("FontAssetPatch");
            }
            var reader = UnityEngine.Object
                .FindAnyObjectByType<App_DocumentReader>();
            if (
                reader != null
                && TryGetEntry(index, out Translation translation)
                && translation?.Key != null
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
                SetDocument(reader, text);
            }
        }

        public void SetDocument(App_DocumentReader reader, string text)
        {
            if (reader is null || text is null) return;
            text = DarkMachineFunctions.ProcessText(text).Replace('’', '\'');
            var pages = text.Split("</page>");
            if (pages is null || pages.Length == 0) return;
            try
            {
                reader.pages = pages.Select(p => p.TrimStart()).ToList();
                var firstPage = reader.pages[0];
                if (firstPage.Contains("AudioClip:"))
                {
                    var clipSegments = firstPage.Split(":");
                    if (clipSegments.Length > 1)
                    {
                        reader.loadedClip = Resources
                            .Load<AudioClip>(clipSegments[1]);
                    }
                    reader.playerSlider.SetValueWithoutNotify(0f);
                    reader.pages.RemoveAt(0);
                    reader.audioSource.clip = reader.loadedClip;
                    reader.audioSource.PlayDelayed(0.5f);
                }
                reader.curPage = 0;
                reader.UpdatePageData();
                reader.UpdateButtons();
            }
            catch
            {
            }
        }
    }
}

