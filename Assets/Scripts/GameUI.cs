using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI dnaText;
    public TextMeshProUGUI infoText;
    
    private TimeManager timeManager;
    private DNAManager dnaManager;
    
    void Start()
    {
        timeManager = FindObjectOfType<TimeManager>();
        dnaManager = FindObjectOfType<DNAManager>();
    }
    
    void Update()
    {
        if (timeManager != null && timeText != null)
        {
            timeText.text = "Day " + timeManager.currentDay + " - " + timeManager.GetTimeString();
        }
        
        if (dnaManager != null && dnaText != null)
        {
            dnaText.text = "DNA: " + dnaManager.totalDNA;
        }
        
        if (timeManager != null && infoText != null)
        {
            if (timeManager.isNight)
            {
                infoText.text = "🌙 DEFEND YOUR FARM!";
                infoText.color = Color.red;
            }
            else
            {
                infoText.text = "☀️ Plant & Prepare";
                infoText.color = Color.green;
            }
        }
    }
}