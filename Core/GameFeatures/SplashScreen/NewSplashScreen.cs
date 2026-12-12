using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewSplashScreen : MonoBehaviour
{
    [SerializeField] private NewSplashImage[] images;

    [SerializeField] private InputActionReference skipButton;
    [SerializeField] private InputActionReference skipAllButton;

    private CancellationToken skipAllToken;
    private CancellationToken skipOneToken;
    private CancellationTokenSource skipAllTokenSource = new();
    private CancellationTokenSource skipOneTokenSource = new();
    private Awaitable playingSplashScreen;
    private async void Start()
    {
        await this.PlaySplashScreens();
    }

    private async Awaitable PlaySplashScreens()
    {
        skipAllTokenSource = new CancellationTokenSource();
        skipAllToken = skipAllTokenSource.Token;
        try
        {
            for (var i = 0; i < images.Length; i++)
            {
                if (skipAllTokenSource.IsCancellationRequested)
                {
                    ConsoleEx.Yellow($"skipAllTokenSource.IsCancellationRequested");
                    break;
                }

                skipOneTokenSource.Dispose();
                skipOneTokenSource = new CancellationTokenSource();

                using var imageCts = CancellationTokenSource.CreateLinkedTokenSource(
                    skipOneTokenSource.Token,
                    skipAllTokenSource.Token);
                try
                {
                    await images[i].PlayImage(imageCts.Token);
                    await Awaitable.NextFrameAsync(imageCts.Token);
                }
                catch (OperationCanceledException) when (imageCts.IsCancellationRequested)
                {
                    // Skip one: continue to the next image.
                    ConsoleEx.Yellow($"Skipped one!");
                    images[i].ForceComplete();

                    // Skip all: the loop condition below stops the sequence.
                }

                if (skipAllTokenSource.IsCancellationRequested)
                {
                    ConsoleEx.Yellow($"skipAllTokenSource.IsCancellationRequested");
                    break;
                }
            }
            ConsoleEx.Green($"Finished showing all images!");
        }
        catch
        {
            ConsoleEx.Green($"Finished due to cancelation!");
            return;
        }
    }

    private void OnSkip(InputAction.CallbackContext obj)
    {
        if (skipOneTokenSource != null && !skipOneTokenSource.IsCancellationRequested)
        {
            skipOneTokenSource.Cancel();
        }
    }

    private void OnSkipAll(InputAction.CallbackContext obj)
    {
        if (skipOneTokenSource != null && !skipOneTokenSource.IsCancellationRequested)
        {
            skipOneTokenSource.Cancel();
        }

        if (skipAllTokenSource != null && !skipAllTokenSource.IsCancellationRequested)
        {
            skipAllTokenSource.Cancel();
        }
    }

    private void OnEnable()
    {
        skipButton.action.started += this.OnSkip;
        skipButton.action.Enable();

        skipAllButton.action.started += this.OnSkipAll;
        skipAllButton.action.Enable();
    }

    private void OnDisable()
    {
        skipButton.action.Disable();
        skipButton.action.started -= this.OnSkip;

        skipAllButton.action.Disable();
        skipAllButton.action.started -= this.OnSkipAll;
    }
    private void OnDestroy()
    {
        skipOneTokenSource?.Dispose();
        skipAllTokenSource?.Dispose();
    }
}
