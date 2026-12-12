using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// This assumes that most of the time for a game, you want the cursor to be locked
/// 
/// Typically this is because we use mouse to aim like in third person or first person games,
/// or are using a gamepad in which case the cursor should be hidden at the least.
/// </summary>
public class CursorManager : MonoBehaviour
{
    private static CursorManager instance;
    [Header("Default Mode")]
    [SerializeField] private bool defaultVisible = false;
    [SerializeField] private CursorLockMode defaultMode = CursorLockMode.Locked;

    [Header("Gamepad Mode")]
    [SerializeField] private bool gamepadVisible = false;
    [SerializeField] private CursorLockMode gamepadMode = CursorLockMode.Locked;
    [Header("KBM Mode")]
    [SerializeField] private bool kbmVisible = false;
    [SerializeField] private bool kbmVisible_sourcesVisible = false;
    [SerializeField] private CursorLockMode kbmMode = CursorLockMode.Locked;
    [SerializeField] private CursorLockMode kbmMode_sourcesVisible = CursorLockMode.Confined;
    [Header("Touch Mode")]
    [SerializeField] private bool touchVisible = false;
    [SerializeField] private CursorLockMode touchMode = CursorLockMode.Locked;

    private static List<string> visibleSources = new List<string>();
    private static ControlSchemeChangedMessage changeMesage;
    [Header("Debug")]
    [SerializeField, EditorReadOnly] private ControlSchemeType debugCurrentSchemeType;
    [SerializeField, EditorReadOnly] private List<string> debugVisibleSources = new List<string>();
    [SerializeField, EditorReadOnly] private bool debugVisible;
    [SerializeField, EditorReadOnly] private CursorLockMode debugCurrentLockMode;

    private void Start()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
        Cursor.lockState = defaultMode;
        Cursor.visible = false;
        if (changeMesage == null)
        {
            changeMesage = Messages.Get<ControlSchemeChangedMessage>();
            changeMesage.AddListener(this.UpdateCursorState);
        }
    }

    private void Update()
    {
        //TODO: Is there a better solution? Does this matter?
        //The dictionary will always be very small(under 10 items)
        //Would this be better/faster as a list?
        //Does this even matter? This should never happen if handled correctly

        //occasionally look for null gameobjects to prevent bugs where there's
        //a record, but it's null so it's requesting visible when it shouldn't
        //var sourceCount = visibleSourcesRequestingCursor.Count;
        //visibleSourcesRequestingCursor = visibleSourcesRequestingCursor
        //    .Where(x => x.Value == null)
        //    .ToDictionary(t => t.Key, t => t.Value);
        //var newCount = visibleSourcesRequestingCursor.Count;

        //there's a change in count, we need to see if we
        //need to update the cursor state
        //if (sourceCount != newCount)
        //{
        //}
        debugCurrentSchemeType = ControlSchemeManager.CurrentSchemeType;
        debugCurrentLockMode = Cursor.lockState;
        debugVisible = Cursor.visible;
        debugVisibleSources = visibleSources;
        this.UpdateCursorState(ControlSchemeManager.CurrentSchemeType);
    }

    public static void SetDefaultMode(bool visible, CursorLockMode lockMode)
    {
        instance.defaultVisible = visible;
        instance.defaultMode = lockMode;
    }
    public static void SetGamepadMode(bool visible, CursorLockMode lockMode)
    {
        instance.gamepadVisible = visible;
        instance.gamepadMode = lockMode;
    }
    public static void SetKBMMode(bool visible, CursorLockMode lockMode)
    {
        instance.kbmVisible = visible;
        instance.kbmMode = lockMode;
    }
    public static void SetKBMMode_SourcesVisible(bool visible, CursorLockMode lockMode)
    {
        instance.kbmVisible_sourcesVisible = visible;
        instance.kbmMode_sourcesVisible = lockMode;
    }
    public static void SetTouchMode(bool visible, CursorLockMode lockMode)
    {
        instance.touchVisible = visible;
        instance.touchMode = lockMode;
    }
    public static void RequestUpdateCursorState()
    {
        instance.UpdateCursorState(ControlSchemeManager.CurrentSchemeType);
    }

    private void UpdateCursorState(ControlSchemeType newType)
    {
        switch (newType)
        {
            case ControlSchemeType.None:
                Cursor.lockState = defaultMode;
                break;
            case ControlSchemeType.KBM:
                if (visibleSources.Count > 0)
                {
                    Cursor.visible = kbmVisible_sourcesVisible;
                    Cursor.lockState = kbmMode_sourcesVisible;
                }
                else
                {
                    Cursor.visible = kbmVisible;
                    Cursor.lockState = kbmMode;
                }
                break;
            case ControlSchemeType.Gamepad:
                Cursor.visible = gamepadVisible;
                Cursor.lockState = gamepadMode;
                break;
            case ControlSchemeType.Touch:
                Cursor.visible = touchVisible;
                Cursor.lockState = touchMode;
                break;
            default:
                break;
        }
    }

    public static void CursorSourceVisible(string name)
    {
        //just in case we don't actually have the cursor manager in a scene
        if (visibleSources == null)
        {
            visibleSources = new List<string>();
        }
        if (!visibleSources.Contains(name))
        {
            visibleSources.Add(name);
            instance?.UpdateCursorState(ControlSchemeManager.CurrentSchemeType);
        }
    }
    public static void CursorSourceHidden(string name)
    {
        //just in case we don't actually have the cursor manager in a scene
        if (visibleSources == null)
        {
            visibleSources = new List<string>();
        }
        if (visibleSources.Contains(name))
        {
            visibleSources.Remove(name);
            instance?.UpdateCursorState(ControlSchemeManager.CurrentSchemeType);
        }
    }
}
