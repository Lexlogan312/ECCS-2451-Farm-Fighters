using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class BackstoryManager : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI displayText;
    public Button nextButton;
    public Image fadePanel;

    [Header("Settings")]
    public float characterDelay = 0.03f;
    public float fadeDuration = 1.5f;

    [Header("Story Sections")]
    [TextArea(3, 8)]
    public string[] sections;

    private int currentIndex = 0;
    private Coroutine typewriterCoroutine;
    private bool isTyping = false;

    void Start()
    {
        nextButton.onClick.AddListener(OnNextPressed);
        displayText.text = "";

        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            c.a = 0f;
            fadePanel.color = c;
        }

        if (sections.Length > 0)
            StartTypewriter(sections[0]);
    }

    void OnNextPressed()
    {
        if (isTyping)
        {
            StopCoroutine(typewriterCoroutine);
            displayText.maxVisibleCharacters = sections[currentIndex].Length;
            isTyping = false;
            return;
        }

        currentIndex++;
        if (currentIndex < sections.Length)
        {
            StartTypewriter(sections[currentIndex]);
        }
        else
        {
            nextButton.interactable = false;
            StartCoroutine(FadeAndLoadScene("Farm"));
        }
    }

    void StartTypewriter(string text)
    {
        typewriterCoroutine = StartCoroutine(TypewriterRoutine(text));
    }

    IEnumerator TypewriterRoutine(string text)
    {
        isTyping = true;
        displayText.text = text;
        displayText.maxVisibleCharacters = 0;

        for (int i = 1; i <= text.Length; i++)
        {
            displayText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(characterDelay);
        }

        isTyping = false;
    }

    IEnumerator FadeAndLoadScene(string sceneName)
    {
        float elapsed = 0f;

        if (fadePanel != null)
            fadePanel.raycastTarget = true;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            Color c = fadePanel.color;
            c.a = alpha;
            fadePanel.color = c;
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}