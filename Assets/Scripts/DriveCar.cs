using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DriveCar : MonoBehaviour {

	public GameObject shield;
	public Joystick joystick;
	public Image joystickBtn;
	public Image touchBtn;
	public GameObject magnet;

    private bool ControlModeJoy = true;
    public float currentSpeed;

    public float rotationSpeed = 20f;
	private float axisTurn;
	private GameManager gameManager;

	

	// Use this for initialization
	public void Start () {

        if (!PlayerPrefs.HasKey("ControlModeJoy"))
		{
			PlayerPrefs.SetInt("ControlModeJoy", 0);
		}

		if (PlayerPrefs.GetInt("ControlModeJoy") == 0)
		{
            ControlModeJoy = true;
        }
		else if (PlayerPrefs.GetInt("ControlModeJoy") == 1)
		{
            ControlModeJoy = false;
        }

        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
		SetControlsJoy(ControlModeJoy);
	}

	public void SetControlsJoy(bool joy)
	{
		ControlModeJoy = joy;
		if (joy)
		{
            PlayerPrefs.SetInt("ControlModeJoy", 0);
            joystickBtn.color = Color.grey;
			touchBtn.color = Color.white;
		}
		else
		{
            PlayerPrefs.SetInt("ControlModeJoy", 1);
            joystickBtn.color = Color.white;
			touchBtn.color = Color.grey;
		}
	}




    // Update is called once per frame
    void Update ()
	{
        float moveDistance = currentSpeed * Time.deltaTime;
        transform.position += transform.forward * moveDistance;
	


        //transform.position += transform.forward * Time.deltaTime * speed;
        if (!gameManager.GetStartMenu())
		{
			if (!ControlModeJoy)
			{
				if (Input.touchCount > 0)
				{
					Touch touch = Input.GetTouch(Input.touchCount - 1);
					if (touch.phase == TouchPhase.Began)
					{
						if (touch.position.x < Screen.width / 2)
							axisTurn = -1;

						if (touch.position.x > Screen.width / 2)
							axisTurn = 1;
					}
				}
				else
				{
					axisTurn = Input.GetAxis("Horizontal");
				}
				transform.Rotate(0, axisTurn * rotationSpeed * Time.deltaTime, 0);
			}
			else
			{
				joystick.gameObject.SetActive(true);
				Vector3 dir = new Vector3(joystick.Direction.x, 0, joystick.Direction.y);
				transform.rotation = Quaternion.LookRotation (Vector3.RotateTowards(transform.forward, dir, 5 *Time.deltaTime, 0f));
			}
		}
		else
		{
			joystick.gameObject.SetActive(false);
		}
		if (!gameManager.IsShield())
		{
			shield.SetActive(false);
		}
		
	}

	void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy")
		|| other.gameObject.CompareTag("TruckEnemy")
		|| other.gameObject.CompareTag("Obstacle"))
        {
            gameManager.DecreaseLife();
        }
		if (other.CompareTag("Coin"))
        {
            gameManager.IncreaseCoins();
            Destroy(other.gameObject);
        }
		else if (other.gameObject.CompareTag("Shield"))
        {
			shield.SetActive(true);
            Destroy(other.gameObject);
            if (gameManager.SetShield())
                   	Destroy(other.gameObject);
        }
		else if (other.gameObject.CompareTag("Shoot"))
		{
			GetComponentInChildren<Shoot>().AddShootLevel();
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Heart"))
        {
			if (gameManager.IncreasePlayerLife())
			{
                Destroy(other.gameObject);

            }
        }
		else if (other.gameObject.CompareTag("Magnet"))
		{
			magnet.GetComponent<magnet>().StartMagnet();
			Destroy(other.gameObject);
        }

    }

    public void DeactivateAllPowers()
	{
        magnet.GetComponent<magnet>().DeactivateMagnet();
        GetComponentInChildren<Shoot>().DeactivateShoot() ;

    }

}
