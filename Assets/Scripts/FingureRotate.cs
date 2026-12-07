using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FingureRotate : MonoBehaviour
{
    public float rotationSpeed = 0.5f;
    public RectTransform areaRotation;
    public bool notTouch = false;

    void Update()
    {
        if(Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (RectTransformUtility.RectangleContainsScreenPoint(areaRotation,touch.position))
            {
                if (touch.phase == TouchPhase.Moved)
                {
                    float rotationY = touch.deltaPosition.x * rotationSpeed;

                    transform.Rotate(0, rotationY, 0);
                    notTouch = true;
                }
            }
            
        }



        if (!notTouch)
        {
            transform.Rotate(0, -Time.deltaTime*10, 0);

        }

    }
}
