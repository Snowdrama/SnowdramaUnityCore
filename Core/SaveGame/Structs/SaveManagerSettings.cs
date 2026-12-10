//using System.IO;
/// <summary>
/// Save Manager 2 has one main change. 
/// 
/// The big thing I wanted to do is also support save slots with multiple saves
/// 
/// Example: KOTOR Allows you to select a character and see all the saves for that character. 
/// So a character is a save slot and a save slot contains multiple saves.
/// 
/// This also includes autosaves, so autosaves for a save slot don't overwrite autosaves from other save slots.
/// </summary>

namespace Snowdrama
{
    #region SaveManagerSettings
    public class SaveManagerSettings
    {
        public bool ShowConsoleMessages = true;
        public int AutoSaveSlotCount = 4;
        public string AutoSaveNameFormat = "Auto Save [VALUE]";
    }

    #endregion
    #region SaveData

    #endregion
    #region SaveInfo
    #endregion
}
