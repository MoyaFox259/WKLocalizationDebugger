## About

This mod is a tool for datamining texts and debugging localizations for White Knuckle.  
![Screenshot01](Screenshot01.jpg)
![Screenshot02](Screenshot02.jpg)
![Screenshot03](Screenshot03.jpg)
![Screenshot04](Screenshot04.jpg)

---

### Prerequisites

**This mod requires the following mods to be installed**:  
- [BepInEx](https://thunderstore.io/c/white-knuckle/p/BepInEx/BepInExPack/)
- [ImuiBepInEx](https://thunderstore.io/c/white-knuckle/p/prideunique/ImuiBepInEx/)
- [WKLib](https://thunderstore.io/c/white-knuckle/p/MonkSilly/WKLib/)

### UI/Feature Walkthrough

**Open the mod's window**:  
> 1\. Open the mod list window by clicking the **Toggle Overlay** button located on the main menu and pause menu.  
>
> 2\. Search for the dropdown labeled **WKLocalizationDebugger** and click to expand it.  
>
> 3\. Click the **Open window** button in the dropdown to open the mod's window.  

You will see a row of tab buttons at the top of the mod's window. Switch to a tab by clicking one of them:  

**Scan**:  
Scan translatable texts in this tab.  
> 1\. Select the targets with the checkboxes.  
> - Click the **Select All** button to select all targets.  
> - Click the **Deselect All** button to clear the selection.  
>
> 2\. Click the **Scan** button in the top-right corner to perform scanning.  

**Export**:  
Export scanned texts as .json files in this tab. The logic is similar to the scan tab.  
> 1\. Specify the absolute path to an existing destination folder in the text field at the top.  
>
> 2\. Select the translations with the checkboxes.  
> - Click the **Select All** button to select all translations.  
> - Click the **Deselect All** button to clear the selection.  
>
> 3\. Click the **Export** button in the top-right corner to perform exporting.  

**Preview**:  
Preview scanned texts in this tab.  
> 1\. Select translations by using the dropdown at the top.  
> - A search bar is included at the top to filter translations by group name.  
>
> 2\. Translations will be displayed in a table.  
> - The left column is the original text.  
> - The right column is the translated text.  
> - A search bar is included at the top to filter translations by key / original text / translated text.  
> - A tooltip with detail information (for example, key of the translation) will display when the text is hovered.  
>
> 3\. If the table has a preview feature, switch and preview the text by clicking it on the table.  
> - Announcement/Recording subtitle table will play the audio clip along with the subtitle if available.  
> - Mother subtitle table will play the subtitle if Mother is spawned.
> - Note table will switch the text on a held note.  
> - Document table cannot be opened when using QuietOS. A workaround is to set key binds for switching texts in the settings tab.  

**Settings**:  
Configure various helpful settings in this tab.  
> Key binds:  
> - **ToggleWindowKey**: Toggle the visibility of the mod's window.  
> - **PreviewPreviousKey**: Switch and preview previous text entry.  
> - **PreviewNextKey**: Switch and preview next text entry.  
> - **ToggleTranslationKey**: Switch between original text and translated text.  
>
> Text size:  
> - **TextSize**: Adjust the text size of the UI. Click the box labeled **R** to reset the text size.  
>
> Font:  
> - **FontFilePath**: The path to the custom font file for the UI. (.ttf file is accepted.)  
> - **FontSampleSize**: Higher = better quality & less max characters rendered on the atlas.  
> - Click the **Load Font** button to apply the custom font.  
> - Click the **Unload Font** button to revert to the default font.  

---

## Credits & Special Thanks

**mimimi_turret**: Programming, icon art  
**sugarlessoil**: Programming, assistance, icon idea  
**Dark Machine Games**: Developing White Knuckle. Thank you for making such an amazing game!  
**prideunique**: Making ImuiBepInEx. A lot of the mod's UI is built with ImuiBepInEx!  
**MonkSilly**: Developing and maintaining WKLib  

---

## Notes

This mod is an **unofficial** translation debugging tool. It is not affiliated with Dark Machine Games.  

None of the code or asset of this mod is ai-generated.  

~~im sorry for the readme i thought it'd be funny if its description is detailed like this lmao but i hope it does help!~~  

