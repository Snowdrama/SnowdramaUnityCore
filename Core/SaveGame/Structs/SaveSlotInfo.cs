using System;
using System.Collections.Generic;


//using System.IO;
using UnityEngine;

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
    #region SaveSlotInfo
    [System.Serializable]
    public class SaveSlotInfo
    {

        //The save slot has it's own info 
        public SaveInfo SaveInfo = new();

        /// <summary>
        /// This is the list of the save info for the save slot
        /// </summary>
        public UnitySerializedDictionary<int, SaveInfo> Saves = new();

        /// <summary>
        /// This is the list of the auto save info for the slot
        /// </summary>
        public UnitySerializedDictionary<int, SaveInfo> AutoSaves = new();

        /// <summary>
        /// The current index of the auto save, used to auto increment auto saves
        /// </summary>
        public int currentAutoSaveIndex;

        /// <summary>
        /// This is the relative path of all the save slots
        /// 
        /// Example:
        /// Application.persistentDataPath/Saves/Slot1/
        /// Application.persistentDataPath/Saves/Slot2/
        /// Application.persistentDataPath/Saves/Slot3/
        /// </summary>
        public string SaveSlotPath = $"{Application.persistentDataPath}/Saves/Slot1/";

        public bool TryGetSave(
            int saveIndex,
            out SaveInfo saveInfo,
            bool isAutoSave = false)
        {
            var saves = isAutoSave ? AutoSaves : Saves;
            return saves.TryGetValue(saveIndex, out saveInfo);
        }

        public void GetOrCreateSave(int saveSlotIndex, int saveIndex, out SaveInfo saveInfo, bool isAutoSave = false)
        {
            var saves = isAutoSave ? AutoSaves : Saves;

            if (!saves.TryGetValue(saveIndex, out saveInfo))
            {
                saveInfo = new SaveInfo()
                {
                    SaveSlotIndex = saveSlotIndex,
                    SaveIndex = saveIndex,
                    SaveDate = DateTime.Now,
                };
                saves.Add(saveIndex, saveInfo);
            }
        }

        public void SetSave(int saveIndex, SaveInfo saveInfo, bool isAutoSave = false)
        {
            var saves = isAutoSave ? AutoSaves : Saves;
            saves[saveIndex] = saveInfo;
        }

        public Dictionary<int, SaveInfo> GetSaves()
        {
            return Saves;
        }
        public Dictionary<int, SaveInfo> GetAutoSaves()
        {
            return Saves;
        }

        public int GetNextAutoSaveIndex(SaveManagerSettings settings)
        {
            var indexToReturn = currentAutoSaveIndex;
            currentAutoSaveIndex++;
            //wrap based on SaveManagerSettings.AutoSaveSlotCount
            currentAutoSaveIndex = currentAutoSaveIndex.BetterMod(settings.AutoSaveSlotCount);
            return indexToReturn;
        }
        public int GetCurrentAutoSaveIndex()
        {
            return currentAutoSaveIndex;
        }
    }

    #endregion
}
