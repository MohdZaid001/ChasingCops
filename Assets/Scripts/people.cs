using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class people : MonoBehaviour
{
    public float speed = 5.0f;
    Animator animator;

    public float rotationSpeed = 180f; // Adjust the rotation speed as needed
    public Vector2 moveArea = new Vector2(100f, 100f); // Adjust the size of the area as needed

    GameObject mainCamera;

    private void Start()
    {
        animator = GetComponent<Animator>();
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        // Start the movement coroutine
        StartCoroutine(MoveRandomly());

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") 
            || other.gameObject.CompareTag("Enemy") 
            || other.gameObject.CompareTag("TruckEnemy")
            || other.gameObject.CompareTag("Bullet"))
        {
            animator.SetBool("walk", false);
            animator.SetBool("die", true);
            Destroy(gameObject, 5f);
        }
        if (other.gameObject.CompareTag("Player"))
        {
            mainCamera = GameObject.FindGameObjectWithTag("MainCamera");

            mainCamera.GetComponent<Animation>().Play("smlShake");

        }
    }

    private IEnumerator MoveRandomly()
    {
        while (true)
        {
            // Generate a random position within the specified area
            Vector3 randomPosition = new Vector3(
                transform.position.x + Random.Range(-moveArea.x / 2, moveArea.x / 2),
                transform.position.y,
                transform.position.z + Random.Range(-moveArea.y / 2, moveArea.y / 2)
            );

            // Rotate towards the random position
            Quaternion targetRotation = Quaternion.LookRotation(randomPosition - transform.position);
            while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                yield return null;
            }

            // Move towards the random position
            while (Vector3.Distance(transform.position, randomPosition) > 0.1f)
            {
                animator.SetBool("walk", true);
                transform.position = Vector3.MoveTowards(transform.position, randomPosition, speed * Time.deltaTime);
                yield return null;
            }

            // Wait for a short time before selecting a new random position
            animator.SetBool("walk", false);
            yield return new WaitForSeconds(Random.Range(1f, 3f));
        }
    }



}
