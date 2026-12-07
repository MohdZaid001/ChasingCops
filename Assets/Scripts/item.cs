using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class item : MonoBehaviour
{
    public GameObject Gb1;
    public GameObject Gb2;


    // Update is called once per frame
    void Update()
    {
        Gb2.SetActive(Gb1);
    }
}
