using UnityEngine;

public class InternetChecker : MonoBehaviour
{
    // Time interval for checking internet connection
    public float checkInterval = 5f; // Check every 5 seconds

    private float timer = 0f;
    public GameManager gameManager;

    void FixedUpdate()
    {
        if (!gameManager.play)
        {
            // Increment timer
            timer += Time.deltaTime;

            // Check internet connection if timer exceeds checkInterval
            if (timer >= checkInterval)
            {
                CheckInternetConnection();
                timer = 0f; // Reset timer
            }
        }       
    }

    void CheckInternetConnection()
    {
        switch (Application.internetReachability)
        {
            case NetworkReachability.NotReachable:
                Debug.Log("No internet connection available.");
                gameManager.online = false;
                break;
            case NetworkReachability.ReachableViaCarrierDataNetwork:
                Debug.Log("Internet is reachable via carrier data network.");
                gameManager.online = true;
                break;
            case NetworkReachability.ReachableViaLocalAreaNetwork:
                Debug.Log("Internet is reachable via WiFi or LAN.");
                gameManager.online = true;
                break;
        }
    }
}
