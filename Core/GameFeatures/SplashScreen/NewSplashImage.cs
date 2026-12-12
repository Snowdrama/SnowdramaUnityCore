using System.Threading;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class NewSplashImage : MonoBehaviour
{
    private Image image;
    [SerializeField] private float fadeInTime = 1.0f;
    [SerializeField] private float holdTime = 1.0f;
    [SerializeField] private float fadeOutTime = 1.0f;
    [SerializeField] private Color imageColor = new Color(1.0f, 1.0f, 1.0f, 1.0f);
    [SerializeField, EditorReadOnly] private float _time;
    [SerializeField, EditorReadOnly] private float _value;
    private float Value
    {
        set
        {
            _value = value;
            this.UpdateImage(_value);
        }

        get => _value;
    }

    private void Start()
    {
        image = this.GetComponent<Image>();
        this.Value = 0;
    }
    public async Awaitable PlayImage(CancellationToken skipOneToken)
    {
        _time = 0.0f;
        while (_time < fadeInTime)
        {
            await Awaitable.NextFrameAsync(skipOneToken);
            _time += Time.deltaTime;
            _time = _time.Clamp(0, fadeInTime);
            this.Value = Mathf.InverseLerp(0, fadeInTime, _time);
        }

        _time = 0.0f;
        while (_time < holdTime)
        {
            await Awaitable.NextFrameAsync(skipOneToken);
            _time += Time.deltaTime;
            _time = _time.Clamp(0, holdTime);
            this.Value = 1.0f;
        }

        _time = 0.0f;
        while (_time < fadeOutTime)
        {
            await Awaitable.NextFrameAsync(skipOneToken);
            _time += Time.deltaTime;
            _time = _time.Clamp(0, fadeOutTime);
            this.Value = Mathf.InverseLerp(fadeOutTime, 0, _time);
        }
    }

    private void UpdateImage(float value)
    {
        value = value.Clamp(0.0f, 1.0f);
        imageColor.a = value;
        image.color = imageColor;
    }

    public void ForceComplete()
    {
        this.Value = 0;
    }

}