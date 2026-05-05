using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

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

    [Header("Temporary Splicing UI")]
    public GameObject splicingPanel;
    public TextMeshProUGUI splicingInfo;

    [Header("Night Overlay")]
    public Image nightOverlay;

    private TimeManager timeManager;
    private FarmingManager farmingManager;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        FindManagers();
        
        if (nightOverlay == null)
        {
            Transform overlayObj = transform.Find("NightOverlay");
            if (overlayObj != null)
            {
                nightOverlay = overlayObj.GetComponent<Image>();
            }
        }
    }
    
    void Update()
    {
        if (timeManager == null || farmingManager == null)
        {
            FindManagers();
        }

        UpdateStatus();
        UpdateHotbar();
        HandleTemporarySplicingInput();
        UpdateNightOverlay();
    }

    void FindManagers()
    {
        timeManager = Object.FindFirstObjectByType<TimeManager>();
        farmingManager = Object.FindFirstObjectByType<FarmingManager>();
    }

    void UpdateNightOverlay()
    {
        if (timeManager == null || nightOverlay == null) return;

        float alpha = 0f;
        float time = timeManager.currentTime;

        // Day starts at 360 (6 AM), Night starts at 1140 (7 PM)
        if (time >= 1140f) // Sunset/Night
        {
            // Fade in over 2 hours (120 minutes), from 1140 to 1260
            float progress = Mathf.Clamp01((time - 1140f) / 120f);
            alpha = Mathf.Lerp(0f, 0.7f, progress);
        }
        else if (time < 360f) // Early morning before reset
        {
            alpha = 0.7f;
        }
        else // Daytime
        {
            alpha = 0f;
        }

        Color c = nightOverlay.color;
        c.a = alpha;
        nightOverlay.color = c;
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
            if (dnaText != null) 
                dnaText.text = $"DNA: <color=red>R:{stats.redDNA}</color> <color=blue>B:{stats.blueDNA}</color> <color=green>G:{stats.greenDNA}</color>";
            
            if (goldText != null) goldText.text = "Gold: " + stats.gold;
            if (energyText != null) energyText.text = "Energy: " + Mathf.FloorToInt(stats.currentEnergy) + "/" + Mathf.FloorToInt(stats.maxEnergy);
        }
        
        if (timeManager != null && infoText != null)
        {
            if (timeManager.isNight)
            {
                EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
                if (spawner != null)
                {
                    infoText.text = $"DEFEND YOUR FARM!\nWave {spawner.CurrentWave}/{spawner.TotalWaves}";
                }
                else
                {
                    infoText.text = "DEFEND YOUR FARM!";
                }
                infoText.color = Color.red;
            }
            else
            {
                infoText.text = "Plant & Prepare";
                infoText.color = Color.green;
            }
        }
    }

    void UpdateHotbar()
    {
        if (farmingManager == null || slotTexts.Count < 6) return;

        // Slot indices: 0: Shovel, 1: Hoe, 2: Bucket, 3: Seeds, 4: Move, 5: Sickle
        FarmingManager.ToolType[] tools = { 
            FarmingManager.ToolType.Shovel, 
            FarmingManager.ToolType.Hoe, 
            FarmingManager.ToolType.Bucket, 
            FarmingManager.ToolType.Seeds, 
            FarmingManager.ToolType.Move,
            FarmingManager.ToolType.Sickle 
        };

        for (int i = 0; i < 6; i++)
        {
            if (i >= slotTexts.Count || slotTexts[i] == null) continue;

            bool isActive = farmingManager.activeTool == tools[i];
            slotTexts[i].color = isActive ? activeColor : inactiveColor;
            slotTexts[i].fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
        }

        // Slot 3 (4: Seeds)
        if (farmingManager.selectedSeed != null)
        {
            if (slotTexts.Count > 3 && slotTexts[3] != null)
                slotTexts[3].text = "4: " + farmingManager.selectedSeed.GetDisplayName();
        }
        else
        {
            if (slotTexts.Count > 3 && slotTexts[3] != null)
                slotTexts[3].text = "4: No Seeds";
        }
        
        // Slot 2 (3: Bucket)
        if (slotTexts.Count > 2 && slotTexts[2] != null)
        {
            int bucketUses = PlayerStatsManager.Instance != null ? PlayerStatsManager.Instance.bucketUses : 0;
            slotTexts[2].text = "3: Bucket (" + bucketUses + ")";
        }

        // Slot 4 (5: Move)
        if (slotTexts.Count > 4 && slotTexts[4] != null)
        {
            if (farmingManager.isHoldingCrop && farmingManager.heldCrop != null)
            {
                slotTexts[4].text = "5: Move [" + farmingManager.heldCrop.cropName + "]";
            }
            else
            {
                slotTexts[4].text = "5: Move";
            }
        }
            
        // Slot 5 (6: Sickle)
        if (slotTexts.Count > 5 && slotTexts[5] != null)
            slotTexts[5].text = "6: Sickle";
    }

    void HandleTemporarySplicingInput()
    {
        if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleSplicingPanel();
        }

        if (splicingPanel != null && splicingPanel.activeSelf)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null) return;

            if (kb.rKey.wasPressedThisFrame) Splice("red");
            if (kb.bKey.wasPressedThisFrame) Splice("blue");
            if (kb.gKey.wasPressedThisFrame) Splice("green");
        }
    }

    void ToggleSplicingPanel()
    {
        if (splicingPanel == null) CreateSplicingPanel();
        splicingPanel.SetActive(!splicingPanel.activeSelf);
        UpdateSplicingInfo();
    }

    void CreateSplicingPanel()
    {
        splicingPanel = new GameObject("SplicingPanel");
        splicingPanel.transform.SetParent(transform, false);
        RectTransform rt = splicingPanel.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 300);
        rt.anchoredPosition = Vector2.zero;
        splicingPanel.AddComponent<Image>().color = new Color(0, 0, 0, 0.8f);

        GameObject infoObj = new GameObject("SplicingInfo");
        infoObj.transform.SetParent(splicingPanel.transform, false);
        splicingInfo = infoObj.AddComponent<TextMeshProUGUI>();
        splicingInfo.fontSize = 20;
        splicingInfo.alignment = TextAlignmentOptions.Center;
        splicingInfo.rectTransform.sizeDelta = new Vector2(380, 280);
    }

    void UpdateSplicingInfo()
    {
        if (splicingInfo == null) return;
        
        if (farmingManager == null || farmingManager.selectedSeed == null)
        {
            splicingInfo.text = "Select a seed in hotbar first!\n(Tab to close)";
            return;
        }

        int goldCost = GeneticsLabManager.Instance != null ? GeneticsLabManager.Instance.splicingCost : 100;
        int dnaCost = GeneticsLabManager.Instance != null ? GeneticsLabManager.Instance.dnaCost : 1;

        splicingInfo.text = $"Splicing: {farmingManager.selectedSeed.GetDisplayName()}\n" +
                            $"<size=16>Cost: {goldCost} Gold + {dnaCost} DNA</size>\n\n" +
                            $"Press <color=red>[R]</color> for Red DNA (Offense)\n" +
                            $"Press <color=blue>[B]</color> for Blue DNA (Defense)\n" +
                            $"Press <color=green>[G]</color> for Green DNA (Utility)\n\n" +
                            $"(Tab to close)";
    }

    void Splice(string type)
    {
        if (farmingManager != null && farmingManager.selectedSeed != null && GeneticsLabManager.Instance != null)
        {
            GeneticsLabManager.Instance.Splice(farmingManager.selectedSeed, type);
            UpdateSplicingInfo();
        }
    }
}