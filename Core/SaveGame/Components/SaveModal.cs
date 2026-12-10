using TMPro;


//using System.IO;
using UnityEngine;
using UnityEngine.UI;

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
    [RequireComponent(typeof(CanvasModal))]
    public class SaveModal : MonoBehaviour
    {
        [SerializeField] private TMP_InputField saveNameInput;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button cancelButton;
        private CanvasModal canvasModal;
        private SaveGameMessage SaveGameMessage;
        private int saveSlotIndex;
        private int saveIndex;
        private string saveName;
        private bool isAutoSave;
        private void Start()
        {
            saveButton.onClick.AddListener(this.OnComplete);
            cancelButton.onClick.AddListener(this.OnCancel);
            canvasModal = this.GetComponent<CanvasModal>();
        }
        private void OnEnable()
        {
            SaveGameMessage = Messages.Get<SaveGameMessage>();
            SaveGameMessage.AddListener(this.OnSaveGame);
        }

        private void OnDisable()
        {
            SaveGameMessage.RemoveListener(this.OnSaveGame);
            Messages.Return<SaveGameMessage>();
        }

        public void OnSaveGame((int saveSlotIndex, int saveIndex, string saveName, bool isAutoSave) args)
        {
            saveSlotIndex = args.saveSlotIndex;
            saveIndex = args.saveIndex;
            saveName = args.saveName;
            isAutoSave = args.isAutoSave;
            saveNameInput.text = args.saveName;
            canvasModal.ShowCanvasModal();
        }

        private void OnComplete()
        {
            saveName = saveNameInput.text;
            SaveDataManager.SaveGame(saveSlotIndex, saveIndex, isAutoSave, saveName);
            canvasModal.HideCanvasModal();
        }

        private void OnCancel()
        {
            canvasModal.HideCanvasModal();
        }
    }
}
