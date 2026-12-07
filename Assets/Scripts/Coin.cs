using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{

    void Start()
    {
        if (!PlayerPrefs.HasKey("Coins"))
        {
            PlayerPrefs.SetInt("Coins", 0);
        }
        if (!PlayerPrefs.HasKey("Diamonds"))
        {
            PlayerPrefs.SetInt("Diamonds", 0);
        }
        if (!PlayerPrefs.HasKey("CurrentPlayer"))
        {
            PlayerPrefs.SetInt("CurrentPlayer", 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 40f * Time.deltaTime, 0);
    }
}
