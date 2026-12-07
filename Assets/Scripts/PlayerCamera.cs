using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour {

	public Transform[] target;

	void Update () {
		transform.position = target[PlayerPrefs.GetInt("CurrentPlayer")].transform.position;
	}
}
