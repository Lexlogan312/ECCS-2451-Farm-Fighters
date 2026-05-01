using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MarketplaceStall : MonoBehaviour
{
    public string cropName;
    public int seedCost = 100;
    public TextMeshPro priceDisplay; 
    
    private Color originalColor;
    private SpriteRenderer sr;
    private Collider2D col;
    private bool isHovered = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        
        if (sr != null) originalColor = sr.color;
        
        if (priceDisplay == null)
        {
            GameObject textObj = new GameObject("PriceDisplay");
            textObj.transform.SetParent(transform);
            textObj.transform.localPosition = new Vector3(0, 0.8f, 0);
            priceDisplay = textObj.AddComponent<TextMeshPro>();
            priceDisplay.fontSize = 3;
            priceDisplay.alignment = TextAlignmentOptions.Center;
            priceDisplay.color = Color.yellow;
            // Ensure the text sorts above the sprites
            priceDisplay.GetComponent<MeshRenderer>().sortingOrder = 10;
        }
        
        priceDisplay.text = $"{seedCost} G";
        priceDisplay.gameObject.SetActive(false); 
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
            if (priceDisplay != null) priceDisplay.gameObject.SetActive(true);
            if (sr != null) sr.color = Color.cyan;
        }
        else if (!currentlyHovered && isHovered)
        {
            isHovered = false;
            if (priceDisplay != null) priceDisplay.gameObject.SetActive(false);
            if (sr != null) sr.color = originalColor;
        }

        if (isHovered && Mouse.current.leftButton.wasPressedThisFrame)
        {
            BuySeed();
        }
    }

    public void BuySeed()
    {
        if (PlayerStatsManager.Instance != null && PlayerStatsManager.Instance.gold >= seedCost)
        {
            PlayerStatsManager.Instance.gold -= seedCost;
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddSeed(cropName, null, 1);
            }
            Debug.Log($"🛒 Purchased 1 {cropName} seed for {seedCost} gold.");
            
            if (sr != null) StartCoroutine(FlashColor(Color.green));
        }
        else
        {
            Debug.Log("❌ Not enough gold to buy seeds!");
            if (sr != null) StartCoroutine(FlashColor(Color.red));
        }
    }

    System.Collections.IEnumerator FlashColor(Color color)
    {
        if (sr == null) yield break;
        sr.color = color;
        yield return new WaitForSeconds(0.2f);
        if (sr != null) sr.color = isHovered ? Color.cyan : originalColor;
    }
}
