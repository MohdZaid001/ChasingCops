using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrivacyTerms : MonoBehaviour
{
    public void OpenPrivacyPolicy()
    {
        string playStoreUrl = "https://sites.google.com/view/playstonestudios/privacypolicy";
        Application.OpenURL(playStoreUrl);
    }

    public void OpenTermsAndConditions()
    {
        string playStoreUrl = "https://sites.google.com/view/playstonestudios/terms-conditions";
        Application.OpenURL(playStoreUrl);
    }

    public void OpenRequestDataDeletion()
    {
        string playStoreUrl = "https://sites.google.com/view/playstonestudios/privacypolicy";
        Application.OpenURL(playStoreUrl);
    }
}
