using UnityEngine;
using TMPro; // Use UnityEngine.UI if using Legacy Text

public class TextChanger : MonoBehaviour
{
    // Drag your Text object into this field in the Inspector
    public TextMeshProUGUI textToChange;

    // This function will be called when the button is clicked
    public void UpdateText()
    {
        textToChange.text = "You clicked the button!";
    }
}