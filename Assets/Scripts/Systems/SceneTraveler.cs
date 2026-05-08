using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTraveler : MonoBehaviour
{
    public string targetScene;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Travel();
        }
    }

    public void Travel()
    {
        Debug.Log($"Travel Triggered: {gameObject.name} -> {targetScene}");
        
        if (PlayerStatsManager.Instance != null)
        {
            // If leaving the Farm, remember exactly which trigger we used
            if (SceneManager.GetActiveScene().name == "Farm")
            {
                PlayerStatsManager.Instance.lastFarmTriggerName = gameObject.name;
                Debug.Log($"Saved return anchor: {gameObject.name}");
            }
            
            PlayerStatsManager.Instance.lastSceneVisited = SceneManager.GetActiveScene().name;
        }

        // Save current scene state if it's the farm
        if (SceneManager.GetActiveScene().name == "Farm" && FarmStateManager.Instance != null)
        {
            FarmStateManager.Instance.SaveFarmState();
        }

        SceneManager.LoadScene(targetScene);
    }
}
