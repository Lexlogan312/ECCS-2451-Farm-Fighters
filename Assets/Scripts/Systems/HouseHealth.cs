using UnityEngine;
using UnityEngine.SceneManagement;

public class HouseHealth : MonoBehaviour
{
    public float maxHealth = 500f;
    public float currentHealth;
    public static HouseHealth Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"🏠 House taking damage! HP: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.LogError("‼️ HOUSE DESTROYED! GAME OVER.");
        // Restart the current scene (day restarts)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
