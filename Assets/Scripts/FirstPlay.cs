using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPlay : MonoBehaviour
{
    [Header("Panels")]
    public GameObject[] onStartOpeningPanel;
    public GameObject[] onStartClosingPanel;
    [Space]
  //  public GameObject[] onPlayOpeningPanel;
    public GameObject[] onPlayClosingPanel;

    // Start is called before the first frame update
    void Start()
    {
        foreach (GameObject go in onStartOpeningPanel)
        {
            go.SetActive(true);
        }
        foreach (GameObject go in onStartClosingPanel)
        {
            go.SetActive(false);
        }
    }

    public void OnPLayGame()
    {
        if (!PlayerPrefs.HasKey("FirstPlay"))
        {
            //First Play

            PlayerPrefs.SetString("FirstPlay","no");
        }
        /*foreach (GameObject go in onPlayOpeningPanel)
        {
            go.SetActive(true);
        }*/
        foreach (GameObject go in onPlayClosingPanel)
        {
            go.SetActive(false);
        }
    }
}
