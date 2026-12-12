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
    [RequireComponent(typeof(CanvasGroup))]
    public class CanvasModal : MonoBehaviour
    {
        private CanvasGroup _group;
        private CanvasGroup CanvasGroup
        {
            get
            {
                if (_group == null)
                {
                    _group = this.GetComponent<CanvasGroup>();
                }
                return _group;
            }
        }
        [SerializeField] private float _fadeTime = 0.5f;
        private float _fadeSpeed => 1.0f / _fadeTime.Clamp(0.01f, float.MaxValue);
        private float _alpha = 0;
        private float Alpha
        {
            get => _alpha;
            set
            {
                if (_alpha != value)
                {
                    _alpha = value;
                    _alpha = _alpha.Clamp(0, 1);
                    this.CanvasGroup.alpha = _alpha;
                    if (_alpha > 0.01f)
                    {
                        this.CanvasGroup.blocksRaycasts = true;
                        this.CanvasGroup.interactable = true;
                        this.CanvasGroup.ignoreParentGroups = true;
                    }
                    else
                    {
                        this.CanvasGroup.blocksRaycasts = false;
                        this.CanvasGroup.interactable = false;
                        this.CanvasGroup.ignoreParentGroups = false;
                    }
                }
            }
        }
        private float targetAlpha;

        private void Update()
        {
            this.Alpha = Mathf.MoveTowards(this.Alpha, targetAlpha, Time.deltaTime * this._fadeSpeed);
        }

        public void ShowCanvasModal()
        {
            targetAlpha = 1.0f;
        }
        public void HideCanvasModal()
        {
            targetAlpha = 0.0f;
        }
    }
}
