using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;
    public GameObject pauseMenuUI;
    public bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Assuming GlobalManagers already does this
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Debug.Log("▶️ Game Resumed");
    }

    public void Pause()
    {
        // Try to find PauseMenu if it was lost during scene transition or reload
        if (pauseMenuUI == null) FindPauseMenu();

        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
            SetupButtons(); // Re-hook buttons every time we pause just to be safe
        }
        
        Time.timeScale = 0f;
        isPaused = true;
        Debug.Log("⏸️ Game Paused");
    }

    void FindPauseMenu()
    {
        GameObject gameUI = GameObject.Find("GameUI");
        if (gameUI != null)
        {
            Transform menu = gameUI.transform.Find("PauseMenu");
            if (menu != null) pauseMenuUI = menu.gameObject;
        }
    }

    void SetupButtons()
    {
        if (pauseMenuUI == null) return;

        // Find buttons in the hierarchy
        Button resumeBtn = pauseMenuUI.transform.Find("Panel/RESUME Button")?.GetComponent<Button>();
        if (resumeBtn != null)
        {
            resumeBtn.onClick.RemoveAllListeners();
            resumeBtn.onClick.AddListener(Resume);
        }

        Button quitBtn = pauseMenuUI.transform.Find("Panel/QUIT TO DESKTOP Button")?.GetComponent<Button>();
        if (quitBtn != null)
        {
            quitBtn.onClick.RemoveAllListeners();
            quitBtn.onClick.AddListener(QuitGame);
        }
    }

    public void RestartDay()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
