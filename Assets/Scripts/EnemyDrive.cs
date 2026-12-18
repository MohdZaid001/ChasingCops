using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyDrive : MonoBehaviour
{
    public GameObject[] Smokes;
    public GameObject prefabExplosion;
    public float acceleration = 2f;
    public float maxSpeed = 30f;
    public float rotationSpeed = 50f;
    private int enemyLife = 3;
    private const float DepopDistance = 90;
    private GameManager gameManager;
    private Transform player;
    private Text comboText;
    private ComboZone comboZone;

    // Start is called before the first frame update
    void Start()
    {
        comboText = GameObject.FindGameObjectWithTag("Combo").GetComponent<Text>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        comboZone = player.GetComponentInChildren<ComboZone>();
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        ChasePlayer();
        CheckDepop();
        UpdateComboText();
    }

    // Chase the player smoothly
    void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

        // Accelerate towards the player
        float distance = (player.position - transform.position).magnitude;
        float speed = Mathf.Clamp(distance * acceleration, 0f, maxSpeed);
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    // Check if the enemy should be destroyed
    void CheckDepop()
    {
        float distance = (player.position - transform.position).magnitude;
        if (distance > DepopDistance)
        {
            Destroy(gameObject);
        }
    }

    // Decrease enemy life
    void DecreaseEnemyLife(int nb = 1)
    {
        if (enemyLife <= 0) return;
        enemyLife -= nb;
        UpdateSmoke();
        if (enemyLife <= 0)
        {
            GameObject expl = Instantiate(prefabExplosion, transform.position, Quaternion.identity);
            gameManager.PlayExplosion();
            Destroy(expl, 1f);
            comboZone.TryAddMultiplierCombo();
            gameManager.AwardPoliceBonus(CompareTag("TruckEnemy"), comboZone.GetMultiplierCombo());
            Destroy(gameObject);
        }
    }

    // Collision handling
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy") || other.gameObject.CompareTag("TruckEnemy"))
        {
            DecreaseEnemyLife();
        }
    }

    // Trigger handling
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
            DecreaseEnemyLife();

        if (other.gameObject.CompareTag("Obstacle"))
            DecreaseEnemyLife();

        if (other.gameObject.CompareTag("Bullet"))
            DecreaseEnemyLife(3);
    }

    // Update smoke effects based on enemy life
    void UpdateSmoke()
    {
        if (enemyLife == 1)
        {
            Smokes[0].SetActive(false);
            Smokes[1].SetActive(true);
        }
        else if (enemyLife == 2)
        {
            Smokes[0].SetActive(true);
            Smokes[1].SetActive(false);
        }
        else if (enemyLife == 3)
        {
            Smokes[0].SetActive(false);
            Smokes[1].SetActive(false);
        }
    }

    // Update combo text display
    void UpdateComboText()
    {
        comboText.text = "";
        if (comboZone.GetMultiplierCombo() > 0 && comboZone.GetComboLevelAmount() > 0.2f)
        {
            comboText.text = "COMBO X" + Mathf.Min(5, comboZone.GetMultiplierCombo());
        }
    }
}
