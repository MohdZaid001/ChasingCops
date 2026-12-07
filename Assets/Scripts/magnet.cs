using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class magnet : MonoBehaviour
{
    private float attractionForce = 3f;
    private float magnetRadius = 12f;
    bool magnet0 = false;
    public GameManager gameManager;
    public Upgrade upgrade;

    void Update()
    {
        if (magnet0)
        {
            gameManager.itemTimer[1].GetComponentInChildren<Slider>().value -= Time.deltaTime;

            // Find all objects with the "Coin" tag
            GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");

            // Iterate through each coin and move it towards the magnet
            foreach (GameObject coin in coins)
            {
                float distance = Vector3.Distance(transform.position, coin.transform.position);

                // Check if the coin is within the magnet radius
                if (distance < magnetRadius)
                {
                    // Calculate the direction towards the magnet
                    Vector3 direction = (transform.position - coin.transform.position).normalized;

                    // Move the coin towards the magnet using Lerping
                    coin.transform.position = Vector3.Lerp(coin.transform.position, transform.position, attractionForce * Time.deltaTime);
                    Destroy(coin,1f);
                }
            }
        }
    }
    public void StartMagnet()
    {
        StartCoroutine(ActivateObject());
    }
    public IEnumerator ActivateObject()
    {
        // Activate the object
        ActivateMagnet();

        // Wait for the specified duration
        yield return new WaitForSeconds(PlayerPrefs.GetFloat("MagnetTimer"));

        // Deactivate the object after the duration
        DeactivateMagnet();
    }

    public void ActivateMagnet()
    {
        if (!PlayerPrefs.HasKey("MagnetTimer"))
        {
            PlayerPrefs.SetFloat("MagnetTimer", upgrade.magnetDuration[PlayerPrefs.GetInt("magnetLevel") - 1]);
        }
        gameManager.itemTimer[1].GetComponentInChildren<Slider>().maxValue = PlayerPrefs.GetFloat("MagnetTimer");
        gameManager.itemTimer[1].GetComponentInChildren<Slider>().value = gameManager.itemTimer[1].GetComponentInChildren<Slider>().maxValue;
        gameManager.itemTimer[1].SetActive(true);
        magnet0 = true;
    }

    public void DeactivateMagnet()
    {
        gameManager.itemTimer[1].SetActive(false);
        magnet0 = false;
    }
}
