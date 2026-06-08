using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
	public float speed;
	public float turnSpeed;
	private Rigidbody2D rb;
	public Boundary boundary;

	public City currentCity;
	public GameObject statUI;
	public Text cn;
	public Text cc;
	public Text cd;
	public Text destination;
	bool statUiActive = false;
	public GameObject destCity;
	public GameObject zoomCam;
	bool zoomActive = false;
	public GameObject dirUI;
	public GameController gameController;

	void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		GameObject[] cities = GameObject.FindGameObjectsWithTag("City");
		GameObject startingCity = cities[UnityEngine.Random.Range(0, cities.Length)];
		gameObject.transform.position = startingCity.transform.position;
		startingCity.tag = "VisitedCity";
	}

	void FixedUpdate()
	{
		float moveVertical = Input.GetAxis("Vertical");

		Vector3 movement = transform.up * moveVertical;
		rb.velocity = movement * this.speed;

		transform.Rotate(0, 0, -Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime);

		if (transform.position.x < boundary.xMin)
			transform.position = new Vector3(boundary.xMax, transform.position.y, transform.position.z);
		if (transform.position.x > boundary.xMax)
			transform.position = new Vector3(boundary.xMin, transform.position.y, transform.position.z);
		if (transform.position.y < boundary.zMin)
			transform.position = new Vector3(transform.position.x, boundary.zMax, transform.position.z);
		if (transform.position.y > boundary.zMax)
			transform.position = new Vector3(transform.position.x, boundary.zMin, transform.position.z);

		if (destCity != null)
		{
			if (Vector3.Distance(transform.position, destCity.transform.position) < 2)
				destination.text = "Press C to land";
			else
				destination.text = "Destination: " + destCity.GetComponent<City>().cityName + "\n" + DirectionToDest(destCity.transform);
		}
	}

	void Update()
	{
		if (Input.GetKeyDown(KeyCode.C))
		{
			statUiActive = !statUiActive;
			if (statUiActive && currentCity != null)
			{
				cn.text = currentCity.cityName;
				cc.text = currentCity.countryName;
				cd.text = currentCity.desc;
				currentCity.tag = "VisitedCity";
				GameObject[] cities = GameObject.FindGameObjectsWithTag("City");
				if (cities.Length > 0 && (destCity == null || destCity.tag == "VisitedCity"))
				{
					if (destCity == null)
						gameController.StartStopwatch();
					destCity = cities[UnityEngine.Random.Range(0, cities.Length)];
					destination.text = "Destination: " + destCity.GetComponent<City>().cityName;
				}
				if (cities.Length == 0)
				{
					gameController.StopStopwatch();
					destCity = null;
					destination.text = "You have visited all cities in the world!\nYour score is "+ gameController.score;
				}
			}
			if (currentCity != null || currentCity == null && !statUiActive)
				statUI.SetActive(statUiActive);
		}
		if (Input.GetKeyDown(KeyCode.Z))
		{
			zoomActive = !zoomActive;
			zoomCam.SetActive(zoomActive);
			dirUI.SetActive(!zoomActive);
		}
	}

	private string DirectionToDest(Transform dest)
	{
		string output = "Fly ";
		float dist1 = Vector3.Distance(transform.position, dest.position);
		float dist2 = 0;
		if (dest.position.x > 0)
			dist2 = Vector3.Distance(transform.position, new Vector3(boundary.xMin - (boundary.xMax - dest.position.x), dest.position.y, dest.position.z));
		if (dest.position.x < 0)
			dist2 = Vector3.Distance(transform.position, new Vector3(dest.position.x - boundary.xMin + boundary.xMax, dest.position.y, dest.position.z));
		float dX = 0;
		float dY = Math.Abs(transform.position.y - dest.position.y);
		if (dist1 < dist2)
		{
			dX = Math.Abs(transform.position.x - dest.position.x);
		}
		else
		{
			if (dest.position.x > 0)
				dX = Math.Abs(transform.position.x - (boundary.xMin - (boundary.xMax - dest.position.x)));
			if (dest.position.x < 0)
				dX = Math.Abs(transform.position.x - (dest.position.x - boundary.xMin + boundary.xMax));
		}
		if (dX < 1)
		{
			if (transform.position.y - dest.position.y > 0)
				output += "directly South";
			else
				output += "directly North";
		}
		else if (Math.Truncate(Math.Atan(dY / dX) * 180 / Math.PI) == 0)
		{
			if (dist1 < dist2)
			{
				if (transform.position.x - dest.position.x > 0)
					output += "directly West";
				else
					output += "directly East";
			}
			else
			{
				if (transform.position.x - dest.position.x > 0)
					output += "directly East";
				else
					output += "directly West";
			}
		}
		else
		{
			output += Math.Truncate(Math.Atan(dY / dX) * 180 / Math.PI) + " degrees ";

			if (dist1 < dist2)
			{
				if (dest.position.x > transform.position.x)
				{
					if (dest.position.y > transform.position.y)
						output += "North of East";
					else
						output += "South of East";
				}
				else
				{
					if (dest.position.y > transform.position.y)
						output += "North of West";
					else
						output += "South of West";
				}
			}
			else
			{
				if (dest.position.x > transform.position.x)
				{
					if (dest.position.y > transform.position.y)
						output += "North of West";
					else
						output += "South of West";
				}
				else
				{
					if (dest.position.y > transform.position.y)
						output += "North of East";
					else
						output += "South of East";
				}
			}
		}
		output += "\nPress Z to toggle zoom";
		return output;
	}
}
