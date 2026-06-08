using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class City : MonoBehaviour
{
    public string cityName;
    public string countryName;
    public string desc;

    void OnTriggerEnter2D(Collider2D other)
    {
        other.gameObject.GetComponent<PlayerController>().currentCity = gameObject.GetComponent<City>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        other.gameObject.GetComponent<PlayerController>().currentCity = null;
    }
}
