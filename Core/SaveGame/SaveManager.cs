using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

//using System.IO;
using UnityEngine;

/// <summary>
/// Save Manager new: support save slots with multiple saves
/// 
/// Example: KOTOR Allows you to select a character and see all the saves for that character. 
/// So a character is a save slot and a save slot contains multiple saves.
/// 
/// This also includes autosaves, so autosaves for a save slot don't overwrite autosaves from other save slots.
/// </summary>

namespace Snowdrama
{

    #region SaveDataManager2
    public class SaveDataManager
    {
        public static readonly string SAVE_PATH = $"{Application.persistentDataPath}/Saves";
        public static readonly string SAVE_MANIFEST_PATH = $"{Application.persistentDataPath}/Saves/manifest.json";
        public static readonly string SAVE_SETTINS_NAME = $"SaveManagerSettings";
        public static readonly string DEFAULT_SAVE_INFO_NAME = "DefaultSaveInfo";
        public static readonly string DEFAULT_SAVE_STORAGE_NAME = "DefaultSaveDataStorage";

        private static SaveInfoManifest saveManifest;
        private static SaveSlotInfo currentSaveSlotInfo;
        private static SaveInfo currentSaveInfo;
        private static JsonSerializerSettings jsonSettings = new JsonSerializerSettings()
        {
            Formatting = Formatting.Indented,
        };
        private static SaveManagerSettings saveManagerSettings;
        #region Bootstrap
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Bootstrap()
        {
            var saveSettingsJson = Resources.Load<TextAsset>(SAVE_SETTINS_NAME).text;
            saveManagerSettings = JsonConvert.DeserializeObject<SaveManagerSettings>(saveSettingsJson);
            //load the save manifest
            if (FileHelper.Exists(SAVE_MANIFEST_PATH))
            {
                var json = FileHelper.ReadAllText(SAVE_MANIFEST_PATH);
                saveManifest = JsonConvert.DeserializeObject<SaveInfoManifest>(json);
            }
            else
            {
                //make a new save manifest
                saveManifest = new SaveInfoManifest();
                FileHelper.WriteAllText(SAVE_MANIFEST_PATH, JsonConvert.SerializeObject(saveManifest, jsonSettings));
            }
        }
        #endregion
        #region Load
        public static void LoadSave(
            int saveSlotIndex = 0,
            int saveIndex = 0,
            bool isAutoSave = false,
            bool loadSceneOnStart = true)
        {
            if (!saveManifest.TryGetSaveSlot(saveSlotIndex, out var slotInfo))
            {
                Debug.LogError($"Save slot {saveSlotIndex} does not exist.");
                return;
            }
            currentSaveSlotInfo = slotInfo;

            // Use saveIndex here, not saveSlotIndex.
            if (!slotInfo.TryGetSave(saveIndex, out var saveInfo, isAutoSave))
            {
                Debug.LogError(
                    $"Save {(isAutoSave ? "auto-save" : "regular save")} " +
                    $"{saveIndex} does not exist in slot {saveSlotIndex}.");
                return;
            }

            currentSaveInfo = saveInfo;

            if (string.IsNullOrWhiteSpace(saveInfo.SavePath) || !FileHelper.Exists(saveInfo.SavePath))
            {
                Debug.LogError($"Save file is missing: {saveInfo.SavePath}");
                return;
            }

            var json = FileHelper.ReadAllText(saveInfo.SavePath);
            var dataStorage = JsonConvert.DeserializeObject<DataStorage>(json);

            GameDataManager.SetGameData(dataStorage);

            if (loadSceneOnStart)
            {
                SceneController.GoToScene(currentSaveInfo.SceneToLoad);
            }
            else
            {
                Debug.LogWarning($"Save loaded, but loading scene '{currentSaveInfo.SceneToLoad}' was prevented.");
            }
        }
        #endregion
        #region NewGame
        public static void NewGame()
        {
            //Get default save data
            var saveInfoJson = Resources.Load<TextAsset>(DEFAULT_SAVE_INFO_NAME).text;
            var saveStorageJson = Resources.Load<TextAsset>(DEFAULT_SAVE_STORAGE_NAME).text;

            var saveInfo = JsonConvert.DeserializeObject<SaveInfo>(saveInfoJson);
            var saveStorage = JsonConvert.DeserializeObject<DataStorage>(saveStorageJson);

            //Send DataStorage to GameDataManager
            GameDataManager.SetGameData(saveStorage);

            //now that the save is loaded into the GameDataManager load the scene
            SceneController.GoToScene(saveInfo.SceneToLoad);
        }
        #endregion
        #region  SaveGame

        public static void SaveGame(
            int saveSlotIndex = 0,
            int saveIndex = 0,
            bool isAutoSave = false,
            string saveName = null,
            string extraData = null,
            string sceneToLoad = null)
        {
            DebugEx.DarkRed($"Saving...");
            SaveGame(GameDataManager.GetGameData(), saveSlotIndex, saveIndex, isAutoSave, saveName, extraData, sceneToLoad);
        }
        private static void SaveGame(
            DataStorage dataToStore,
            int saveSlotIndex = 0,
            int saveIndex = 0,
            bool isAutoSave = false,
            string saveName = null,
            string extraData = null,
            string sceneToLoad = null)
        {

            if (dataToStore == null)
            {
                Debug.LogError("Cannot save: dataToStore is null.");
                return;
            }

            // Directory has all the saves
            var slotDirectory = $"{SAVE_PATH}/SaveSlot{saveSlotIndex}";
            Directory.CreateDirectory(slotDirectory);
            // Keep autosaves separate so they cannot overwrite regular saves.
            saveManifest.GetOrCreateSaveSlot(saveSlotIndex, out var slot);
            slot.SaveSlotPath = slotDirectory;

            //we need to get the save slot, since auto saves don't choose the slot
            var name = "";
            if (isAutoSave)
            {
                saveIndex = slot.GetNextAutoSaveIndex(saveManagerSettings);
                DebugEx.Log($"Saving Auto Save to slot: {saveIndex}");
                name = saveManagerSettings.AutoSaveNameFormat.Replace("[VALUE]", $"{saveIndex + 1}");
            }
            else
            {
                name = !string.IsNullOrWhiteSpace(saveName) ? saveName : $"Save Game {saveIndex + 1}";
            }

            var savePath = $"{slotDirectory}/{(isAutoSave ? $"AutoSave{saveIndex}.json" : $"Save{saveIndex}.json")}";

            var saveInfo = new SaveInfo
            {
                Name = name,
                Extra = !string.IsNullOrWhiteSpace(extraData) ? extraData : $"",
                SaveDate = DateTime.Now,
                SavePath = savePath,
                SaveIndex = saveIndex,
                SaveSlotIndex = saveSlotIndex,
                IsAutoSave = isAutoSave,
                SceneToLoad = SceneController.GetCurrentMainScene()
            };

            File.WriteAllText(savePath, JsonConvert.SerializeObject(dataToStore, jsonSettings));



            slot.SetSave(saveIndex, saveInfo, isAutoSave);
            SaveManifest();
        }
        #endregion
        #region  DeleteSave
        public static bool DeleteSave(
            int saveSlotIndex,
            int saveIndex,
            bool isAutoSave = false)
        {

            if (!saveManifest.TryGetSaveSlot(saveSlotIndex, out var slot) ||
                !slot.TryGetSave(saveIndex, out var saveInfo, isAutoSave))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(saveInfo.SavePath) &&
                FileHelper.Exists(saveInfo.SavePath))
            {
                FileHelper.Delete(saveInfo.SavePath);
            }

            if (isAutoSave)
            {
                slot.AutoSaves.Remove(saveIndex);
            }
            else
            {
                slot.Saves.Remove(saveIndex);
            }

            // Remove an empty slot from the manifest.
            if (slot.Saves.Count == 0 && slot.AutoSaves.Count == 0)
            {
                saveManifest.SaveSlots.Remove(saveSlotIndex);
            }

            SaveManifest();
            return true;
        }
        #endregion
        #region SaveManifest
        private static void SaveManifest()
        {
            DirectoryHelper.CreateDirectory(SAVE_PATH);
            FileHelper.WriteAllText(SAVE_MANIFEST_PATH, JsonConvert.SerializeObject(saveManifest, jsonSettings));
        }
        #endregion

        #region Accessors

        public static Dictionary<int, SaveSlotInfo> GetSaveSlots()
        {
            return saveManifest.GetSaveSlots();
        }
        public static Dictionary<int, SaveInfo> GetSaves(int saveSlot)
        {
            if (saveManifest.TryGetSaveSlot(saveSlot, out var slot))
            {
                return slot.GetSaves();
            }
            return new();
        }
        public static bool TryGetSave(int saveSlotIndex, int saveIndex, out SaveInfo save)
        {
            if (saveManifest.TryGetSaveSlot(saveSlotIndex, out var slotInfo))
            {
                if (slotInfo.TryGetSave(saveIndex, out var saveInfo))
                {
                    save = saveInfo;
                    return true;
                }
            }
            save = default;
            return false;
        }

        #endregion




        #region Editor
#if UNITY_EDITOR
        [MenuItem("Snowdrama/Required/Create Save Manager Settings JSON")]
        public static void CreateSaveManagerSettingsJSON()
        {
            SaveManagerSettings defaultData = new()
            {
                ShowConsoleMessages = true,
                AutoSaveSlotCount = 4,
                AutoSaveNameFormat = "Auto Save [VALUE]",
            };

            var dataString = JsonConvert.SerializeObject(defaultData, jsonSettings);
            if (!FileHelper.Exists($"Assets/Resources/SaveManagerSettings.jsonc"))
            {
                FileHelper.WriteAllText($"Assets/Resources/SaveManagerSettings.jsonc", dataString);
                AssetDatabase.Refresh();
            }
            else
            {
                Debug.LogError("DANGER! ENSURE YOU ACTUALLY WANT TO DO THIS!!! " +
                    "Can't overwrite SaveManagerSettings.jsonc because it already exists! " +
                    "Overwriting this would delete any scene configuration you have! " +
                    "Check the SaveManagerSettings.jsonc file and ensure you actually want to delete it! " +
                    "If this ACTUALLY intended please manually delete the SaveManagerSettings.jsonc and run again. ");
            }
        }
#endif
        #endregion

    }
    #endregion
}
