using UnityEngine;

public class Toast : MonoBehaviour
{
    public void ShowToast(string message)
    {
        // Check if the current platform is Android
        if (Application.platform == RuntimePlatform.Android)
        {
            // Access the UnityPlayer class
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");

            // Access the current activity (context) using UnityPlayer
            AndroidJavaObject unityActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

            // Access the Toast class from Android
            AndroidJavaClass toastClass = new AndroidJavaClass("android.widget.Toast");

            // Create a Toast object
            AndroidJavaObject toast = toastClass.CallStatic<AndroidJavaObject>("makeText", unityActivity, message, toastClass.GetStatic<int>("LENGTH_SHORT"));

            // Show the Toast message
            toast.Call("show");
        }
        else
        {
            Debug.LogWarning("Toast message can only be shown on Android devices.");
        }
    }
}
