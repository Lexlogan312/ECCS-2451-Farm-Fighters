using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DNAWorkshopUI : MonoBehaviour
{
    public static DNAWorkshopUI Instance;

    public GameObject menuPanel;
    public TextMeshProUGUI titleText;
    public Transform buttonsContainer;

    private string currentDnaType;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            CreateMenuUI(); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void CreateMenuUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("WorkshopCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        menuPanel = new GameObject("DNAWorkshopMenu");
        menuPanel.transform.SetParent(canvas.transform, false);
        RectTransform rt = menuPanel.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(450, 450);
        rt.anchoredPosition = Vector2.zero;
        menuPanel.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

        GameObject titleObj = new GameObject("MenuTitle");
        titleObj.transform.SetParent(menuPanel.transform, false);
        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.fontSize = 30;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.rectTransform.anchoredPosition = new Vector2(0, 160);
        titleText.rectTransform.sizeDelta = new Vector2(380, 50);

        GameObject containerObj = new GameObject("ButtonsContainer");
        containerObj.transform.SetParent(menuPanel.transform, false);
        RectTransform cRt = containerObj.AddComponent<RectTransform>();
        cRt.anchoredPosition = new Vector2(0, -45);
        cRt.sizeDelta = new Vector2(450, 300);
        VerticalLayoutGroup vlg = containerObj.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 60;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlHeight = true;
        vlg.childControlWidth = true;
        vlg.childForceExpandHeight = false;

        buttonsContainer = containerObj.transform;

        // Close Button
        GameObject closeBtnObj = new GameObject("CloseButton");
        closeBtnObj.transform.SetParent(menuPanel.transform, false);
        RectTransform closeRt = closeBtnObj.AddComponent<RectTransform>();
        closeRt.sizeDelta = new Vector2(100, 40);
        closeRt.anchoredPosition = new Vector2(0, -160); 
        Image closeImg = closeBtnObj.AddComponent<Image>();
        closeImg.color = Color.gray;
        Button closeBtn = closeBtnObj.AddComponent<Button>();
        closeBtn.onClick.AddListener(CloseMenu);
        
        GameObject closeTextObj = new GameObject("Text");
        closeTextObj.transform.SetParent(closeBtnObj.transform, false);
        TextMeshProUGUI closeText = closeTextObj.AddComponent<TextMeshProUGUI>();
        closeText.text = "Close";
        closeText.color = Color.white;
        closeText.alignment = TextAlignmentOptions.Center;
        closeText.rectTransform.sizeDelta = new Vector2(100, 40);

        menuPanel.SetActive(false);
    }

    public void OpenMenu(string dnaType)
    {
        currentDnaType = dnaType.ToLower();
        
        if (menuPanel == null) CreateMenuUI();

        // Clear old buttons
        foreach (Transform child in buttonsContainer)
        {
            Destroy(child.gameObject);
        }

        string[] traits = { };
        if (currentDnaType == "red")
        {
            titleText.text = "<color=red>Offensive Traits</color>";
            traits = new string[] { "Fire", "Poison", "Attack Speed", "Piercing", "Multi-Shot" };
        }
        else if (currentDnaType == "blue")
        {
            titleText.text = "<color=blue>Defensive Traits</color>";
            traits = new string[] { "Armor", "Thorns", "Regen", "Shield" };
        }
        else if (currentDnaType == "green")
        {
            titleText.text = "<color=green>Utility Traits</color>";
            traits = new string[] { "Fast-Grow", "Multi-Harvest", "Gold Generator", "Spread" };
        }

        int goldCost = GeneticsLabManager.Instance != null ? GeneticsLabManager.Instance.splicingCost : 100;
        int dnaCost = GeneticsLabManager.Instance != null ? GeneticsLabManager.Instance.dnaCost : 1;

        foreach (string trait in traits)
        {
            CreateTraitButton(trait, goldCost, dnaCost);
        }

        menuPanel.SetActive(true);
    }

    void CreateTraitButton(string traitName, int goldCost, int dnaCost)
    {
        GameObject btnObj = new GameObject($"Btn_{traitName}");
        btnObj.transform.SetParent(buttonsContainer, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(450, 50);
        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f);
        
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => OnTraitSelected(traitName));

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = $"{traitName} <size=20>({goldCost}G + {dnaCost} DNA)</size>";
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.rectTransform.sizeDelta = new Vector2(450, 50);
    }

    void OnTraitSelected(string traitName)
    {
        if (FarmingManager.Instance != null && FarmingManager.Instance.selectedSeed != null && GeneticsLabManager.Instance != null)
        {
            bool success = GeneticsLabManager.Instance.SpliceSpecific(FarmingManager.Instance.selectedSeed, currentDnaType, traitName);
            if (success)
            {
                CloseMenu();
            }
        }
    }

    public void CloseMenu()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
    }
}
