using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class Shoot : MonoBehaviour
{
    public GameObject[] gun;
    public GameObject prefabBullet;
    private float nextTime = 0.0f;
    private float interval = 0.5f;

    bool shoot = false;

    public GameManager gameManager;
    public Upgrade upgrade;

    private void Start()
    {
        GameObject manager = GameObject.FindGameObjectWithTag("GameManager");
        gameManager = manager.GetComponent<GameManager>();
    }
    public void AddShootLevel()
    {
        if (!PlayerPrefs.HasKey("GunTimer"))
        {
            PlayerPrefs.SetFloat("GunTimer", upgrade.gunDuration[PlayerPrefs.GetInt("gunLevel") - 1]);
        }
        gameManager.itemTimer[2].GetComponentInChildren<Slider>().maxValue = PlayerPrefs.GetFloat("GunTimer");
        gameManager.itemTimer[2].GetComponentInChildren<Slider>().value = gameManager.itemTimer[2].GetComponentInChildren<Slider>().maxValue;
        gameManager.itemTimer[2].SetActive(true);
        shoot = true;
    }

    void GunTimer()
    {
        gameManager.itemTimer[2].SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(!shoot)
        {
            gun[0].SetActive(false);
            gun[1].SetActive(false);
            gun[2].SetActive(false);
            gameManager.itemTimer[2].GetComponentInChildren<Slider>().value = 0;
        }
        if (shoot)
        {
            gameManager.itemTimer[2].GetComponentInChildren<Slider>().value -= Time.deltaTime;
        }
        if (gameManager.itemTimer[2].GetComponentInChildren<Slider>().value == 0)
        {
            GunTimer();
            shoot = false;

        }

        if (Time.time >= nextTime)
        {

            if (shoot)
            {
                if (upgrade.type[PlayerPrefs.GetInt("gunLevel") - 1] ==1 )
                {
                    GameObject bullet0 = GameObject.Instantiate(prefabBullet, transform.position, transform.rotation);
                    Destroy(bullet0, 1.5f);
                    gun[1].SetActive(false);
                    gun[2].SetActive(false);
                    gun[0].SetActive(true);
                }
                if (upgrade.type[PlayerPrefs.GetInt("gunLevel") - 1] ==2)
                {
                    GameObject bullet1 = GameObject.Instantiate(prefabBullet, transform.position + transform.right, transform.rotation);
                    Destroy(bullet1, 1.5f);
                    GameObject bullet2 = GameObject.Instantiate(prefabBullet, transform.position - transform.right, transform.rotation);
                    Destroy(bullet2, 1.5f);
                    gun[0].SetActive(false);
                    gun[2].SetActive(false);
                    gun[1].SetActive(true);

                }
                if (upgrade.type[PlayerPrefs.GetInt("gunLevel") - 1] == 3)
                {
                    GameObject bullet0 = GameObject.Instantiate(prefabBullet, transform.position, transform.rotation);
                    Destroy(bullet0, 1.5f);
                    GameObject bullet1 = GameObject.Instantiate(prefabBullet, transform.position + transform.right, transform.rotation);
                    Destroy(bullet1, 1.5f);
                    GameObject bullet2 = GameObject.Instantiate(prefabBullet, transform.position - transform.right, transform.rotation);
                    Destroy(bullet2, 1.5f);
                    gun[0].SetActive(false);
                    gun[1].SetActive(false);
                    gun[2].SetActive(true);

                }
            }
            nextTime += interval;

        }
    }

    public void DeactivateShoot()
    {
        shoot = false;
    }
}
