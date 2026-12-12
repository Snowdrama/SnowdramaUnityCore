using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private SplashScreenImage[] images;

    [Header("Wait after Images")]
    [SerializeField] private float _endDelay = 0.3f;

    [Header("SceneTransition")]
    [SerializeField] private SceneController_TransitionKeyObject _goToSceneObject;

    //local stuff
    [Header("Debug")]
    [SerializeField, EditorReadOnly] private SplashState _state;
    [SerializeField, EditorReadOnly] private SplashScreenImage _currentImage;
    [SerializeField, EditorReadOnly] private float _currentEndTime = 0.0f;
    [SerializeField, EditorReadOnly] private int splashIndex = 0;
    [SerializeField, EditorReadOnly] private float localTime = 0.0f;

    private enum SplashState
    {
        ShowingImages,
        Ending,
        Transitioning,
        Waiting,
    }


    private void Start()
    {
        splashIndex = 0;
        localTime = 0.0f;
        _currentEndTime = _endDelay;
    }

    //private async Awaitable<bool> ShowImages()
    //{
    //    var currentIndex = 0;

    //    while (currentIndex < images.Length)
    //    {
    //        var localTime = 0.0f;
    //        var currentImage = images[currentIndex];
    //        while (localTime < _currentImage.TotalDuration)
    //        {
    //            _currentImage.UpdateSplashImage(localTime);
    //            await Awaitable.NextFrameAsync();
    //            localTime += Time.deltaTime;
    //        }
    //        currentIndex++;
    //    }
    //    return true;
    //}

    private void Update()
    {
        //make sure we have images...
        if (images == null || images.Length == 0)
        {
            Debug.LogError($"No Splash Images!!! Make sure to set some up!");
            _state = SplashState.Transitioning;
            return;
        }

        switch (_state)
        {
            case SplashState.ShowingImages:
                this.UpdateImages();
                break;
            case SplashState.Ending:
                _currentEndTime -= Time.deltaTime;
                if (_currentEndTime < 0.0f)
                {
                    _state = SplashState.Transitioning;
                }
                break;
            case SplashState.Transitioning:
                _state = SplashState.Waiting;
                if (_goToSceneObject != null)
                {
                    _goToSceneObject?.GoToScene();
                }
                else
                {
                    Debug.LogError($"No GoToSceneObject set in SplashScreenThing! Splash screen is stuck!");
                }

                break;
            case SplashState.Waiting:
                break;
            default:
                break;
        }
    }


    private void UpdateImages()
    {
        //select an image if you can
        if (_currentImage == null && splashIndex < images.Length)
        {
            ConsoleEx.Yellow($"Selecting splash to play: {splashIndex}");
            localTime = 0.0f;
            _currentImage = images[splashIndex];
        }

        //if we're somehow still null we probably fucked up
        if (_currentImage == null)
        {
            Debug.LogError($"Image is null! May have run out of images early!");
            _state = SplashState.Ending;
            return;
        }

        //count up to the duration of the image
        if (localTime <= _currentImage.TotalDuration)
        {
            localTime += Time.deltaTime;
            _currentImage.UpdateSplashImage(localTime);
            return;
        }

        //Settup for the next one
        if (localTime >= _currentImage.TotalDuration)
        {
            localTime = 0.0f;
            splashIndex++;


            if (splashIndex < images.Length)
            {
                ConsoleEx.Yellow($"Moving on to: {splashIndex}");
                _currentImage = null;
                return;
            }
            else
            {
                ConsoleEx.Green($"Finished {splashIndex} ending now!");
                _state = SplashState.Ending;
                return;
            }
        }

    }
}
