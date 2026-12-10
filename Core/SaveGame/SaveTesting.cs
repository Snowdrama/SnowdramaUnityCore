using Snowdrama;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SaveTesting : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private bool LoadManifest = false;
    [SerializeField] private bool LoadSaveSlots = false;
    [SerializeField] private List<SaveSlotInfo> saveSlots = new List<SaveSlotInfo>();
    [SerializeField] private List<SaveInfo> saves = new List<SaveInfo>();

    [Header("Active Save Info")]
    [SerializeField] private int SaveSlotIndex;
    [SerializeField] private int SaveIndex;
    [SerializeField] private string SaveName;
    [SerializeField] private bool isAutoSave;
    [Header("Load")]
    [SerializeField] private int LoadSaveSlotIndex = 0;
    [SerializeField] private int LoadSaveIndex = 0;
    [SerializeField] private bool LoadSaveSlot = false;
    [Header("Save")]
    [SerializeField] private int SaveSaveSlotIndex = 0;
    [SerializeField] private int SaveSaveIndex = 0;
    [SerializeField] private bool SaveSaveSlot = false;
    [Header("Save")]
    [SerializeField] private int AutoSaveCounter = 0;
    [SerializeField] private bool NewAutoSave = false;

    [Header("DataStuff")]
    public bool writeGameData;
    public bool loadGameData;
    public float testFloat;
    public int testInt;
    public string testString;

    private void Start()
    {

    }

    private void Update()
    {
        if (LoadManifest)
        {
            LoadManifest = false;
            saveSlots = SaveDataManager.GetSaveSlots().Values.ToList();
        }
        if (LoadSaveSlots)
        {
            LoadSaveSlots = false;
            saves = SaveDataManager.GetSaves(LoadSaveSlotIndex).Values.ToList();
        }
        if (LoadSaveSlot)
        {
            LoadSaveSlot = false;
            if (SaveDataManager.TryGetSave(LoadSaveSlotIndex, LoadSaveIndex, out var save))
            {
                SaveSlotIndex = save.SaveSlotIndex;
                SaveIndex = save.SaveIndex;
                SaveName = save.Name;
                isAutoSave = save.IsAutoSave;

                LoadSaveSlotIndex = save.SaveSlotIndex;
                LoadSaveIndex = save.SaveIndex;

                SaveSaveSlotIndex = save.SaveSlotIndex;
                SaveSaveIndex = save.SaveIndex;

                SaveDataManager.LoadSave(save.SaveSlotIndex, save.SaveIndex, save.IsAutoSave, false);
            }

        }

        if (NewAutoSave)
        {
            NewAutoSave = false;
            SaveDataManager.SaveGame(SaveSlotIndex, SaveIndex, true);
        }

        if (SaveSaveSlot)
        {
            SaveSaveSlot = false;
            SaveDataManager.SaveGame(SaveSaveSlotIndex, SaveSaveIndex, isAutoSave, SaveName);
        }

        if (writeGameData)
        {
            writeGameData = false;
            GameDataManager.Set_float("testFloat", testFloat);
            GameDataManager.Set_int("testInt", testInt);
            GameDataManager.Set_string("testString", testString);
        }

        if (loadGameData)
        {
            loadGameData = false;
            testFloat = GameDataManager.Get_float("testFloat", 0);
            testInt = GameDataManager.Get_int("testInt", 0);
            testString = GameDataManager.Get_string("testString", "");
        }
    }
}
