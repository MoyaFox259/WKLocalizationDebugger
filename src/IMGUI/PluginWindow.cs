using System;
using System.Linq;
using System.Collections.Generic;
using BepInEx.Configuration;
using Imui.Core;
using Imui.Controls;
using UnityEngine;
using UnityEngine.EventSystems;
using WKLib.API.UI;
using WKLib.API.Input;
using WKLocalizationDebugger.IMGUI.Tabs;
using WKLocalizationDebugger.IMGUI.Controls;

namespace WKLocalizationDebugger.IMGUI
{
    public class PluginWindow : WKLibWindow
    {
        public string WindowName;
        public float WindowWidth;
        public float WindowHeight;
        public bool IsLastFrameOpen;
        public int ActiveTabIndex;
        public ITab ActiveTab;
        public List<ITab> Tabs;
        public List<string> TabNames;

        public PluginWindow()
        {
            isOpen = false;
            IsLastFrameOpen = false;
            WindowName = Plugin.PLUGIN_NAME;
            WindowWidth = 800f;
            WindowHeight = 600f;
            ActiveTabIndex = 0;
            Tabs = [
                new ScanTab(),
                new ExportTab(),
                new PreviewTab(),
                new SettingsTab()
            ];
            TabNames = Tabs.Select(t => t.TabName).ToList();
            SetActiveTab("Settings");
        }

        public void SetActiveTab(string tabName)
        {
            if (Tabs is null) return;
            var tabIndex = Tabs.FindIndex(t => t.TabName == tabName);
            if (tabIndex < 0) return;
            ActiveTabIndex = tabIndex;
            UpdateActiveTab();
        }

        public void UpdateActiveTab()
        {
            if (
                Tabs != null
                && ActiveTabIndex >= 0
                && ActiveTabIndex < Tabs.Count
            )
            {
                ActiveTab = Tabs[ActiveTabIndex];
                ActiveTab?.Update();
            }
        }

        public void ToggleOpen()
        {
            if (OS_Manager.inUse) return;
            isOpen = !isOpen;
        }

        public void UnlockInput()
        {
            var input = EventSystem.current?.currentInputModule?.input;
            input?.imeCompositionMode = IMECompositionMode.On;
            input?.compositionCursorPos = new Vector2(20f, 50f);
            Cursor.lockState = CursorLockMode.None;
            CL_GameManager.showCursor = true;
            CL_GameManager.gMan?.lockPlayerInput = true;
        }

        public void LockInput()
        {
            if (OS_Manager.inUse || CommandConsole.IsConsoleVisible()) return;
            var input = EventSystem.current?.currentInputModule?.input;
            input?.imeCompositionMode = IMECompositionMode.Auto;
            CL_GameManager.gMan?.lockPlayerInput = false;
            if (
                CL_GameManager.IsInGame()
                && !CL_GameManager.isDead()
                && !(CL_GameManager.gMan?.isPaused ?? false)
            )
            {
                Cursor.lockState = CursorLockMode.Locked;
                CL_GameManager.showCursor = false;
            }
        }

        public bool IsKeyDown(ConfigEntry<KeyCode> keyConfig) =>
            keyConfig != null && InputUtility.GetKeyDown(keyConfig.Value);

        public override void HandleInput(ImGui gui)
        {
            if (IsKeyDown(ConfigManager.ToggleWindowKey))
            {
                ToggleOpen();
            }
            Tabs?.ForEach(i => HandleTabInput(i));
        }

        public void HandleTabInput(ITab tab)
        {
            if (tab is PreviewTab p)
            {
                var selectedTable = p.SelectedTable;
                if (IsKeyDown(ConfigManager.PreviewPreviousKey))
                {
                    selectedTable?.SelectAboveCell();
                }
                if (IsKeyDown(ConfigManager.PreviewNextKey))
                {
                    selectedTable?.SelectBelowCell();
                }
                if (IsKeyDown(ConfigManager.ToggleTranslationKey))
                {
                    selectedTable?.ToggleTranslation();
                }
            }
        }

        public override void Draw(ImGui gui, bool isRootPanelOpen)
        {
            if (
                !OS_Manager.inUse
                && gui.BeginWindow(
                    WindowName,
                    ref isOpen,
                    new ImSize(WindowWidth, WindowHeight),
                    ImWindowFlag.None
                )
            )
            {
                DrawTabBar(gui);
                DrawTabContent(gui);
                gui.EndWindow();
            }
            if (IsLastFrameOpen != isOpen)
            {
                if (isOpen)
                {
                    UnlockInput();
                }
                else
                {
                    LockInput();
                }
                IsLastFrameOpen = isOpen;
            }
        }

        public void DrawTabBar(ImGui gui)
        {
            if (CustomTabBar.Draw(gui, TabNames, ref ActiveTabIndex))
            {
                UpdateActiveTab();
            }
        }

        public void DrawTabContent(ImGui gui) => ActiveTab?.Draw(gui);
    }
}

