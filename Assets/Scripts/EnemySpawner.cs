using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy References")]
    public List<GameObject> enemyPrefabs;
    public List<GameObject> enemyList;

    [Header("Player Cars")]
    public GameObject[] player;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 0.2f;
    [SerializeField] private float minSpawnDistance = 50f;
    [SerializeField] private float maxSpawnDistance = 65f;
    [SerializeField] private float minimumEnemyGap = 12f;

    private GameManager gameManager;
    private float nextSpawnTime;

    private const int MaxPoliceCars = 4;
    private const int MaxPoliceTrucks = 2;

    private void Start()
    {
        gameManager = GetComponent<GameManager>();
    }

    private void Update()
    {
        if (gameManager == null ||
            gameManager.IsDead() ||
            gameManager.GetStartMenu() ||
            Time.timeScale == 0f)
        {
            return;
        }

        if (Time.time < nextSpawnTime)
            return;

        nextSpawnTime = Time.time + spawnInterval;

        Transform activePlayer = GetActivePlayer();

        if (activePlayer == null)
            return;

        GameObject[] policeCars =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject[] policeTrucks =
            GameObject.FindGameObjectsWithTag("TruckEnemy");

        if (policeCars.Length < MaxPoliceCars)
        {
            SpawnEnemy(
                0,
                activePlayer,
                policeCars,
                policeTrucks
            );

            return;
        }

        int score = gameManager.GetScore();

        if (score > 200)
        {
            int requiredTrucks = Mathf.Min(
                score / 200,
                MaxPoliceTrucks
            );

            if (policeTrucks.Length < requiredTrucks)
            {
                SpawnEnemy(
                    1,
                    activePlayer,
                    policeCars,
                    policeTrucks
                );
            }
        }
    }

    private Transform GetActivePlayer()
    {
        if (player == null || player.Length == 0)
            return null;

        int selectedCar = PlayerPrefs.GetInt(
            "CurrentPlayer", 0
        );

        if (selectedCar >= 0 &&
            selectedCar < player.Length &&
            player[selectedCar] != null &&
            player[selectedCar].activeInHierarchy)
        {
            return player[selectedCar].transform;
        }

        // Fallback if selected index is invalid.
        foreach (GameObject car in player)
        {
            if (car != null && car.activeInHierarchy)
                return car.transform;
        }

        return null;
    }

    private void SpawnEnemy(
        int prefabIndex,
        Transform target,
        GameObject[] policeCars,
        GameObject[] policeTrucks)
    {
        if (enemyPrefabs == null ||
            prefabIndex >= enemyPrefabs.Count ||
            enemyPrefabs[prefabIndex] == null)
        {
            return;
        }

        Vector3 forward = Vector3.ProjectOnPlane(
            target.forward,
            Vector3.up
        ).normalized;

        if (forward.sqrMagnitude < 0.01f)
            forward = Vector3.forward;

        int randomStart = Random.Range(0, 8);

        for (int i = 0; i < 8; i++)
        {
            int directionIndex = (randomStart + i) % 8;

            float angle = directionIndex * 45f;

            Vector3 direction =
                Quaternion.Euler(0f, angle, 0f) * forward;

            float distance = Random.Range(
                minSpawnDistance,
                maxSpawnDistance
            );

            Vector3 spawnPosition =
                target.position + direction * distance;

            spawnPosition.y = target.position.y;

            if (!IsSpawnPositionValid(
                spawnPosition, policeCars, policeTrucks))
            {
                continue;
            }

            Vector3 lookDirection =
                target.position - spawnPosition;

            lookDirection.y = 0f;

            Quaternion spawnRotation =
                Quaternion.LookRotation(lookDirection);

            Instantiate(
                enemyPrefabs[prefabIndex],
                spawnPosition,
                spawnRotation
            );

            return;
        }
    }

    private bool IsSpawnPositionValid(
        Vector3 position,
        GameObject[] policeCars,
        GameObject[] policeTrucks)
    {
        float minGapSquared =
            minimumEnemyGap * minimumEnemyGap;

        foreach (GameObject enemy in policeCars)
        {
            if (enemy != null &&
                (enemy.transform.position - position)
                .sqrMagnitude < minGapSquared)
            {
                return false;
            }
        }

        foreach (GameObject truck in policeTrucks)
        {
            if (truck != null &&
                (truck.transform.position - position)
                .sqrMagnitude < minGapSquared)
            {
                return false;
            }
        }

        return true;
    }

    public void DestroyEnemies()
    {
        foreach (GameObject enemy in
            GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(enemy);
        }

        foreach (GameObject truck in
            GameObject.FindGameObjectsWithTag("TruckEnemy"))
        {
            Destroy(truck);
        }

        nextSpawnTime = Time.time;
    }
}