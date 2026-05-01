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
        Debug.Log("Traveling to " + targetScene);
        
        // Save current scene state if it's the farm
        if (SceneManager.GetActiveScene().name == "Farm" && FarmStateManager.Instance != null)
        {
            FarmStateManager.Instance.SaveFarmState();
        }

        SceneManager.LoadScene(targetScene);
    }
}
