using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    public float time = 0;
    public TextMeshProUGUI text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseTime()
    {
        time += 10;
        text.text = "10:" + time + "AM";
    }
}
