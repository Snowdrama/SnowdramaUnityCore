using System;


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
    #region SaveInfo

    [System.Serializable]
    public class SaveInfo
    {
        /// <summary>
        /// The save slot index
        /// </summary>
        public int SaveSlotIndex = 0;
        /// <summary>
        /// The save index
        /// </summary>
        public int SaveIndex = 0;
        /// <summary>
        /// Is the save an auto save
        /// </summary>
        public bool IsAutoSave = false;
        /// <summary>
        /// The name ofthe save
        /// </summary>
        public string Name = "Save 1";
        /// <summary>
        /// The date/time the game was saved
        /// </summary>
        public DateTime SaveDate = DateTime.Now;

        /// <summary>
        /// Used for things like a save description or some other per-game identifier
        /// </summary>
        public string Extra = "This is save 1.";

        /// <summary>
        /// Notes what scene should be loaded when this save is loaded
        /// </summary>
        public string SceneToLoad = "MainMenuScene";
        /// <summary>
        /// This is the relative path to the thing that contains the SaveData
        /// 
        /// Example:
        /// Save1.json
        /// 
        /// when combined with a save slot this gets a full path
        /// Application.persistentDataPath/Saves/Slot1/ + Save1.json
        /// 
        /// When used not with a save slot this can be a full path like:
        /// Application.persistentDataPath/Saves/Save1.json
        /// </summary>
        public string SavePath = "Save1.json";
    }
    #endregion
}
