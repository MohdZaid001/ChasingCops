using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BackButtonManager : MonoBehaviour
{
    [Header("Screens To Close")]
    [SerializeField] private GameObject[] screens;

    [Header("Exit Settings")]
    [SerializeField, Min(0.1f)]
    private float exitTime = 2f;

    private float lastBackTime = float.NegativeInfinity;

    private void Update()
    {
        bool backPressed = false;

#if ENABLE_LEGACY_INPUT_MANAGER
        backPressed |= Input.GetKeyDown(KeyCode.Escape);
#endif

#if ENABLE_INPUT_SYSTEM
        backPressed |= Keyboard.current != null &&
                       Keyboard.current.escapeKey.wasPressedThisFrame;
#endif

        if (backPressed)
        {
            OnBackPressed();
        }
    }

    public void OnBackPressed()
    {
        // Close screens if any screen is active
        if (HasActiveScreen())
        {
            CloseAllScreens();

            lastBackTime = float.NegativeInfinity;
            return;
        }

        // Exit if back is pressed again within the time limit
        if (Time.unscaledTime - lastBackTime <= exitTime)
        {
            ExitGame();
            return;
        }

        // First back press
        lastBackTime = Time.unscaledTime;

        ShowToast("Press back again to exit");
    }

    private bool HasActiveScreen()
    {
        foreach (GameObject screen in screens)
        {
            if (screen != null && screen.activeInHierarchy)
            {
                return true;
            }
        }

        return false;
    }

    public void CloseAllScreens()
    {
        foreach (GameObject screen in screens)
        {
            if (screen != null && screen.activeSelf)
            {
                screen.SetActive(false);
            }
        }
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        Debug.Log("[BackButton] Game Exit Requested");
#else
        Application.Quit();
#endif
    }

    private void ShowToast(string message)
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        try
        {
            using (AndroidJavaClass unityPlayer =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject activity =
                    unityPlayer.GetStatic<AndroidJavaObject>(
                        "currentActivity"
                    );

                activity.Call(
                    "runOnUiThread",
                    new AndroidJavaRunnable(() =>
                    {
                        using (activity)
                        using (AndroidJavaClass toastClass =
                            new AndroidJavaClass("android.widget.Toast"))
                        {
                            int duration =
                                toastClass.GetStatic<int>("LENGTH_SHORT");

                            using (AndroidJavaObject toast =
                                toastClass.CallStatic<AndroidJavaObject>(
                                    "makeText",
                                    activity,
                                    message,
                                    duration))
                            {
                                toast.Call("show");
                            }
                        }
                    })
                );
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning(
                "[BackButton] Toast failed: " + exception.Message
            );
        }

#else

        Debug.Log(message);

#endif
    }
}