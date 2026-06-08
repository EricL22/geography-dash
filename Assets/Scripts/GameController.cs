using System.IO;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public GameObject obj;
    Text text;
    City city;

    bool stopwatchActive = false;
    float currentTime;
    public int score;
    public float multiplier = 0;

    void Awake()
    {
        currentTime = 0;
        GenerateCities();
    }

    public void GenerateCities()
    {
        string path = Application.dataPath + "/positions.txt";
        StreamReader reader = new StreamReader(path);
        string parsed = reader.ReadToEnd();
        reader.Close();

        char lineBreak = '#';
        int lines = parsed.Count(f => (f == lineBreak));
        multiplier = lines * 10000f;

        for (int i = 0; i < lines; i++)
        {
            string x_string = parsed.Substring(parsed.IndexOf(";") + 1, parsed.IndexOf(";", parsed.IndexOf(";") + 1) - parsed.IndexOf(";") - 1);
            string y_string = parsed.Substring(
                parsed.IndexOf(";", parsed.IndexOf(";") + 1) + 1,
                parsed.IndexOf(";", parsed.IndexOf(";", parsed.IndexOf(";") + 1) + 1) - parsed.IndexOf(";", parsed.IndexOf(";") + 1) - 1
            );
            float x = float.Parse(x_string, NumberStyles.Float);
            float y = float.Parse(y_string, NumberStyles.Float);
            GameObject go = Instantiate(obj, new Vector3(x, y, 0f), Quaternion.identity);
            text = go.GetComponentInChildren<Text>();
            city = go.GetComponent<City>();
            city.cityName = parsed.Substring(0, parsed.IndexOf(":")).Replace("\n", "");
            text.text = city.cityName;
            city.countryName = parsed.Substring(parsed.IndexOf(":") + 1, parsed.IndexOf(";") - parsed.IndexOf(":") - 1);
            city.desc = parsed.Substring(
                parsed.IndexOf(";", parsed.IndexOf(";", parsed.IndexOf(";") + 1) + 1) + 1,
                parsed.IndexOf("#") - parsed.IndexOf(";", parsed.IndexOf(";", parsed.IndexOf(";") + 1) + 1) - 1
            );

            parsed = parsed.Substring(parsed.IndexOf("#") + 1);

            /*int freq = 0;
            Debug.Log(parsed.IndexOf("#", brek+1));
            foreach (char c in parsed)
            {
                brek++;
                if (c == '#')
                    freq++;
                if (freq == i)
                    break;
            }*/
        }
    }

    void Update()
    {
        if (stopwatchActive)
            currentTime += Time.deltaTime;
        score = Mathf.RoundToInt(multiplier / currentTime);
    }

    public void StartStopwatch()
    {
        stopwatchActive = true;
    }

    public void StopStopwatch()
    {
        stopwatchActive = false;
    }
}
