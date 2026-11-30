using System;
using Imui.Core;
using Imui.Controls;
using UnityEngine;
using UnityEngine.EventSystems;
using WKLib.Core.UI;

namespace WKLocalizationDebugger.IMGUI.Controls
{
    public static class TextEditWithIMESupport
    {
        public static bool IMETextEdit(
            this ImGui gui,
            ref string text,
            string placeholder
        )
        {
            var isChanged = false;
            isChanged = gui.TextEdit(ref text, hint: placeholder);
            if (gui.IsControlHovered(gui.LastControl) || isChanged)
            {
                UpdateIME();
            }
            return isChanged;
        }

        public static void UpdateIME()
        {
            var input = EventSystem.current?.currentInputModule?.input;
            if (input is null) return;
            input.imeCompositionMode = IMECompositionMode.On;
            input.compositionCursorPos = new Vector2(20f, 50f);
        }
    }
}

