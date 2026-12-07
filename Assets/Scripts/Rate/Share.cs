using System.Globalization;
using System;
using UnityEngine;

public class Share : MonoBehaviour
{
    private string playStoreLink = "https://play.google.com/store/apps/details?id=com.PlayStoneStudios.ChasingCops";

    public void ShareAppLink()
    {
        // Check if the platform is Android
        if (Application.platform == RuntimePlatform.Android)
        {
            // Create a share intent
            AndroidJavaClass intentClass = new AndroidJavaClass("android.content.Intent");
            AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent");
            intentObject.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
            intentObject.Call<AndroidJavaObject>("setType", "text/plain");
            intentObject.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), "🚗🚓 Dodge the law in \"Chasing Cops\"! \r\n🕹 Control your car, outrun the cops, and set high scores in this casual driving adventure!🏁 \r\nPlay now: " + playStoreLink+" \r\n#ChasingCops #CasualGaming #HighScoreChase");

            // Get the Unity player activity
            AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

            // Start the activity for sharing
            currentActivity.Call("startActivity", intentObject);
        }
        else
        {
            // Fallback for platforms that do not support native sharing
            Debug.LogWarning("Native sharing is not supported on this platform.");
        }
    }
}

