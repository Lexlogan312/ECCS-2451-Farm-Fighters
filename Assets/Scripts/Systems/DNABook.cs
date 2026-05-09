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
            hoverText.alignment = TextAlignmentOptions.Center;
            hoverText.GetComponent<MeshRenderer>().sortingOrder = 10;
        }
        else
        {
            textObj = textObjTransform.gameObject;
            hoverText = textObj.GetComponent<TextMeshPro>();
        }

        // Clean up the QuadBG if it exists from previous code
        Transform quad = textObjTransform != null ? textObjTransform.Find("QuadBG") : null;
        GameObject bgObj;
        if (quad == null)
        {
            bgObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(bgObj.GetComponent<Collider>());
            bgObj.name = "QuadBG";
            bgObj.transform.SetParent(hoverText.transform);
            bgObj.transform.localPosition = new Vector3(0, 0, 0.1f); 
            
            Renderer bgRenderer = bgObj.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Sprites/Default"));
            mat.color = new Color(0, 0, 0, 0.8f); // Slightly darker, still transparent
            bgRenderer.material = mat;
            bgRenderer.sortingOrder = 9; 
        }
        else
        {
            bgObj = quad.gameObject;
            // Ensure material is correct
            Renderer bgRenderer = bgObj.GetComponent<Renderer>();
            if (bgRenderer.sharedMaterial != null) {
                bgRenderer.sharedMaterial.color = new Color(0, 0, 0, 0.8f);
            }
        }

        hoverText.fontSize = 5;
        hoverText.fontStyle = FontStyles.Bold;
        hoverText.outlineWidth = 0.15f; 
        hoverText.outlineColor = new Color32(0, 0, 0, 255);

        if (dnaType.ToLower() == "red") hoverText.text = "<color=#FF2222>Offensive Upgrades</color>";
        else if (dnaType.ToLower() == "blue") hoverText.text = "<color=#22CCFF>Defensive Upgrades</color>";
        else if (dnaType.ToLower() == "green") hoverText.text = "<color=#22FF22>Utility Upgrades</color>";

        hoverText.ForceMeshUpdate();
        Vector2 bounds = hoverText.GetRenderedValues(false);
        bgObj.transform.localScale = new Vector3(bounds.x + 0.5f, bounds.y + 0.2f, 1f);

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
