using System.Collections.Generic;
using UnityEngine;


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
    #region SaveInfoManifest
    [System.Serializable]
    public class SaveInfoManifest
    {
        public static readonly string SAVE_PATH = $"{Application.persistentDataPath}/Saves/";
        public UnitySerializedDictionary<int, SaveSlotInfo> SaveSlots = new UnitySerializedDictionary<int, SaveSlotInfo>();
        public bool TryGetSaveSlot(int slotIndex, out SaveSlotInfo saveInfo)
        {
            return SaveSlots.TryGetValue(slotIndex, out saveInfo);
        }

        public void GetOrCreateSaveSlot(int slotIndex, out SaveSlotInfo saveInfo)
        {
            if (!SaveSlots.TryGetValue(slotIndex, out saveInfo))
            {
                saveInfo = new SaveSlotInfo()
                {
                    SaveSlotPath = $"{SAVE_PATH}/SaveSlot{slotIndex}"
                };
                SaveSlots.Add(slotIndex, saveInfo);
            }
        }

        public void SetSaveSlot(int slotIndex, SaveSlotInfo saveInfo)
        {
            SaveSlots[slotIndex] = saveInfo;
        }

        public Dictionary<int, SaveSlotInfo> GetSaveSlots()
        {
            return SaveSlots;
        }
    }

    #endregion
}
