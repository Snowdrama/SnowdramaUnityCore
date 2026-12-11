using Snowdrama;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Confirmation Modals are for showing choices
/// to the player, like yes/no
/// 
/// Examples: 
/// "Are you sure you want to delete save 4? -> Yes -> No"
/// "Do you want to dismantle this item? -> Yes -> No"
/// "Are you sure you want to exit to the desktop? -> Keep Playing -> Exit Game"
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ModalConfirmation : MonoBehaviour
{
    [SerializeField] private TMP_Text modalText;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TMP_Text cancelButtonText;
    [SerializeField] private Button okButton;
    [SerializeField] private TMP_Text okButtonText;

    private OpenConfirmationModalMessage saveModalMessage;
    private ModalButtonData ok;
    private ModalButtonData cancel;

    private CanvasModal canvasModal;
    private void Start()
    {
        cancelButton.onClick.AddListener(this.CancelPressed);
        okButton.onClick.AddListener(this.OkPressed);
        canvasModal = this.GetComponent<CanvasModal>();
        canvasModal.HideCanvasModal();
    }

    private void OnEnable()
    {
        saveModalMessage = Messages.Get<OpenConfirmationModalMessage>();
        saveModalMessage.AddListener(this.OpenModal);
    }

    private void OnDisable()
    {
        saveModalMessage.RemoveListener(this.OpenModal);
        saveModalMessage = null;
        Messages.Return<OpenConfirmationModalMessage>();
    }

    public void OpenModal(string setModalText, ModalButtonData okModalData, ModalButtonData cancelModalData)
    {
        modalText.text = setModalText;
        ok = okModalData;
        cancel = cancelModalData;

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

        if (cancel.disableTime > 0)
        {
            cancelButton.interactable = false;
            cancelButtonText.text = $"{cancel.text} ({cancel.disableTime:F1})";
        }
        else
        {
            cancelButton.interactable = true;
            cancelButtonText.text = $"{cancel.text}";
        }
        canvasModal.ShowCanvasModal();
    }


    private void CancelPressed()
    {
        cancel.pressCallback?.Invoke();
        canvasModal.HideCanvasModal();
    }

    private void OkPressed()
    {
        ok.pressCallback?.Invoke();
        canvasModal.HideCanvasModal();
    }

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

        if (cancel.disableTime > 0)
        {
            cancel.disableTime -= Time.unscaledDeltaTime;
            cancelButton.interactable = false;
            cancelButtonText.text = $"{cancel.text} ({cancel.disableTime:F1})";
            if (cancel.disableTime <= 0)
            {
                cancelButton.interactable = true;
                cancelButtonText.text = $"{cancel.text}";
            }
        }
    }
}
