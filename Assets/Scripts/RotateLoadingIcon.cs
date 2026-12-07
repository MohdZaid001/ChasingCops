using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class RotateLoadingIcon : MonoBehaviour
{
    // Speed of rotation
    public float rotationSpeed = 200f;


    void Update()
    {
 
        // Rotate the GameObject around its up axis (Y-axis)
        transform.Rotate(Vector3.forward, -rotationSpeed * Time.deltaTime);
    }
}
