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
    [RequireComponent(typeof(Button))]
    public class SaveButton : MonoBehaviour
    {
        private Button button;
        private int saveSlotIndex;
        private int saveIndex;
        private string saveName;
        private void Start()
        {
            button = this.GetComponent<Button>();
            button.onClick.AddListener(this.OnClick);
        }
        public void SetSaveInfo(int saveSlotIndex, int saveIndex, string saveName)
        {
            this.saveSlotIndex = saveSlotIndex;
            this.saveIndex = saveIndex;
            this.saveName = saveName;
        }
        private void OnClick()
        {
            Messages.Get<SaveGameMessage>().Dispatch((saveSlotIndex, saveIndex, saveName, false));
        }

        private void Save()
        {
        }
    }
}
