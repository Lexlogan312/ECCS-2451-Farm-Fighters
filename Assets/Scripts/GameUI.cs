using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameUI : MonoBehaviour
{
    [Header("Status Texts")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI dnaText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI energyText;
    public TextMeshProUGUI infoText;
    
    [Header("Hotbar")]
    public GameObject hotbarPanel;
    public List<TextMeshProUGUI> slotTexts = new List<TextMeshProUGUI>();
    public Color activeColor = Color.yellow;
    public Color inactiveColor = Color.white;

    private TimeManager timeManager;
    private FarmingManager farmingManager;
    
    void Start()
    {
        timeManager = Object.FindFirstObjectByType<TimeManager>();
        farmingManager = Object.FindFirstObjectByType<FarmingManager>();
        
        // Auto-link if needed (useful if I create them via script later)
        if (!timeText) timeText = transform.Find("TimeText")?.GetComponent<TextMeshProUGUI>();
        if (!dnaText) dnaText = transform.Find("DNAText")?.GetComponent<TextMeshProUGUI>();
        if (!goldText) goldText = transform.Find("GoldText")?.GetComponent<TextMeshProUGUI>();
        if (!energyText) energyText = transform.Find("EnergyText")?.GetComponent<TextMeshProUGUI>();
        if (!infoText) infoText = transform.Find("InfoText")?.GetComponent<TextMeshProUGUI>();
    }
    
    void Update()
    {
        UpdateStatus();
        UpdateHotbar();
    }

    void UpdateStatus()
    {
        if (timeManager != null && timeText != null)
        {
            timeText.text = "Day " + timeManager.currentDay + " - " + timeManager.GetTimeString();
        }
        
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats != null)
        {
            if (dnaText != null) dnaText.text = "DNA: " + stats.totalDNA;
            if (goldText != null) goldText.text = "Gold: " + stats.gold;
            if (energyText != null) energyText.text = "Energy: " + Mathf.FloorToInt(stats.currentEnergy) + "/" + Mathf.FloorToInt(stats.maxEnergy);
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

    void UpdateHotbar()
    {
        if (farmingManager == null || slotTexts.Count < 6) return;

        // Tool highlights
        for (int i = 0; i < 6; i++)
        {
            bool isActive = false;
            
            // Map index to tool
            if (i == 0) isActive = farmingManager.activeTool == FarmingManager.ToolType.Shovel;
            if (i == 1) isActive = farmingManager.activeTool == FarmingManager.ToolType.Hoe;
            if (i == 2) isActive = farmingManager.activeTool == FarmingManager.ToolType.Bucket;
            if (i == 3) isActive = farmingManager.activeTool == FarmingManager.ToolType.Seeds;
            if (i == 5) isActive = farmingManager.activeTool == FarmingManager.ToolType.Sickle;

            slotTexts[i].color = isActive ? activeColor : inactiveColor;
            slotTexts[i].fontSize = isActive ? 24 : 18;
        }

        // Specific text for seeds slot
        if (farmingManager.selectedCrop != null)
        {
            slotTexts[3].text = "4: " + farmingManager.selectedCrop.cropName;
        }
        
        // Bucket uses in hotbar
        slotTexts[2].text = "3: Bucket (" + farmingManager.bucketUses + ")";
    }
}
