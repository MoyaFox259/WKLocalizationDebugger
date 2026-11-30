using System;
using WKLocalizationDebugger.Localization;

namespace WKLocalizationDebugger
{
    public static class TranslationManager
    {
        public static TranslationCatalog Catalog { get; internal set; }
        public static TranslationExporter Exporter { get; internal set; }

        public static void Initialize()
        {
            Catalog = new();
            Exporter = new();
        }
    }
}

