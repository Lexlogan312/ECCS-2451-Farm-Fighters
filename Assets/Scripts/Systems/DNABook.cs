using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class DNABook : MonoBehaviour
{
    public string dnaType; // "red", "blue", "green"
    private Color originalColor;
    private SpriteRenderer sr;
    private TextMeshPro hoverText;
    private Collider2D col;
    private bool isHovered = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        
        if (sr != null) originalColor = sr.color;

        Transform textObjTransform = transform.Find("HoverText");
        GameObject textObj;
        
        if (textObjTransform == null)
        {
            textObj = new GameObject("HoverText");
            textObj.transform.SetParent(transform);
            textObj.transform.localPosition = new Vector3(0, 0.85f, 0);
            hoverText = textObj.AddComponent<TextMeshPro>();
            hoverText.fontSize = 4;
            hoverText.alignment = TextAlignmentOptions.Center;
            hoverText.GetComponent<MeshRenderer>().sortingOrder = 10;
        }
        else
        {
            textObj = textObjTransform.gameObject;
            hoverText = textObj.GetComponent<TextMeshPro>();
        }

        if (dnaType.ToLower() == "red") hoverText.text = "<color=red>Offensive Upgrades</color>";
        else if (dnaType.ToLower() == "blue") hoverText.text = "<color=blue>Defensive Upgrades</color>";
        else if (dnaType.ToLower() == "green") hoverText.text = "<color=green>Utility Upgrades</color>";
        
        hoverText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Mouse.current == null || col == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, -cam.transform.position.z));
        
        bool currentlyHovered = col.OverlapPoint(worldPos);

        if (currentlyHovered && !isHovered)
        {
            isHovered = true;
            OnHoverEnter();
        }
        else if (!currentlyHovered && isHovered)
        {
            isHovered = false;
            OnHoverExit();
        }

        if (isHovered && Mouse.current.leftButton.wasPressedThisFrame)
        {
            OnClick();
        }
    }

    void OnHoverEnter()
    {
        if (sr != null) sr.color = Color.white * 1.5f; // Highlight
        
        // Only show if we have a seed selected
        if (FarmingManager.Instance != null && FarmingManager.Instance.selectedSeed != null)
        {
            if (hoverText != null) hoverText.gameObject.SetActive(true);
        }
    }

    void OnHoverExit()
    {
        if (sr != null) sr.color = originalColor;
        if (hoverText != null) hoverText.gameObject.SetActive(false);
    }

    void OnClick()
    {
        if (FarmingManager.Instance != null && FarmingManager.Instance.selectedSeed != null)
        {
            if (DNAWorkshopUI.Instance == null)
            {
                GameObject uiObj = new GameObject("DNAWorkshopUIManager");
                uiObj.AddComponent<DNAWorkshopUI>();
            }

            if (DNAWorkshopUI.Instance != null)
            {
                DNAWorkshopUI.Instance.OpenMenu(dnaType);
            }
            else
            {
                Debug.Log("❌ Failed to create DNAWorkshopUI!");
            }
        }
        else
        {
            Debug.Log("❌ You must have a seed selected in your hotbar to splice!");
        }
    }
}
