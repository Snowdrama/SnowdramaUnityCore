using Snowdrama;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Notice Modals are for showing information
/// to the player but don't have a choice
/// 
/// Examples: 
/// "Save in slot 4 doesn't exist -> Ok"
/// "Can't delete last object -> Ok"
/// "Needs a key to open -> Ok"
/// </summary>
[RequireComponent(typeof(CanvasModal))]
public class ModalNotice : MonoBehaviour
{
    [SerializeField] private GameObject modalPanel;
    [SerializeField] private GameObject DarkBackground;
    [SerializeField] private TMP_Text modalText;
    [SerializeField] private Button okButton;
    [SerializeField] private TMP_Text okButtonText;

    private OpenNoticeModalMessage saveModalMessage;
    private ModalButtonData ok;
    private CanvasModal canvasModal;
    private void Start()
    {
        okButton.onClick.AddListener(this.OkPressed);
        canvasModal = this.GetComponent<CanvasModal>();
        canvasModal.HideCanvasModal();
    }

    private void OnEnable()
    {
        saveModalMessage = Messages.Get<OpenNoticeModalMessage>();
        saveModalMessage.AddListener(this.OpenModal);
    }

    private void OnDisable()
    {
        saveModalMessage.RemoveListener(this.OpenModal);
        saveModalMessage = null;
        Messages.Return<OpenNoticeModalMessage>();
    }

    public void OpenModal(string setModalText, ModalButtonData okModalData)
    {

        modalText.text = setModalText;
        ok = okModalData;

        if (ok.disableTime > 0)
        {
            okButton.interactable = false;
            okButtonText.text = $"{ok.text} ({ok.disableTime:F1})";
        }
        else
        {
            okButton.interactable = true;
            okButtonText.text = $"{ok.text}";
        }
        canvasModal.ShowCanvasModal();
    }
    private void OkPressed()
    {
        ok.pressCallback?.Invoke();
        canvasModal.HideCanvasModal();
    }

    // Update is called once per frame
    private void Update()
    {
        if (ok.disableTime > 0)
        {
            ok.disableTime -= Time.unscaledDeltaTime;
            okButton.interactable = false;
            okButtonText.text = $"{ok.text} ({ok.disableTime:F1})";
            if (ok.disableTime <= 0)
            {
                okButton.interactable = true;
                okButtonText.text = $"{ok.text}";
            }
        }
    }
}
