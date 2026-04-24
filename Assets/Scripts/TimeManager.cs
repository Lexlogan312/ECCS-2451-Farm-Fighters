using UnityEngine;
using UnityEngine.Events;

public class TimeManager : MonoBehaviour
{
    public float currentTime = 360f; // 6 AM
    public int currentDay = 1;
    public bool isNight = false;
    
    public UnityEvent OnNightStart;
    public UnityEvent OnDayStart;
    
    void Update()
    {
        currentTime += Time.deltaTime * 4f;
        
        if (currentTime >= 1140f && !isNight)
        {
            isNight = true;
            OnNightStart?.Invoke();
            Debug.Log("🌙 NIGHT BEGINS!");
        }
        
        if (currentTime >= 1440f)
        {
            currentTime = 360f;
            currentDay++;
            isNight = false;
            OnDayStart?.Invoke();
            Debug.Log("☀️ DAY " + currentDay);
        }
    }
    
    public string GetTimeString()
    {
        int hours = Mathf.FloorToInt(currentTime / 60f);
        int minutes = Mathf.FloorToInt(currentTime % 60f);
        string period = hours >= 12 ? "PM" : "AM";
        int displayHours = hours > 12 ? hours - 12 : hours;
        if (displayHours == 0) displayHours = 12;
        return displayHours + ":" + minutes.ToString("00") + " " + period;
    }
}