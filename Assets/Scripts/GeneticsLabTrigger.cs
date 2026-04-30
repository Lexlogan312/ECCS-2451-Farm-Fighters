using UnityEngine;
using UnityEngine.InputSystem;

public class GeneticsLabTrigger : MonoBehaviour
{
    private bool playerNearby = false;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Press G to upgrade a plant!");
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
    
    void Update()
    {
        if (playerNearby && Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
        {
            UpgradePlant();
        }
    }

    void UpgradePlant()
    {
        DNAManager dna = Object.FindFirstObjectByType<DNAManager>();
        if (dna == null || !dna.CanUpgrade())
        {
            Debug.Log("Need " + (dna != null ? dna.dnaPerUpgrade.ToString() : "??") + " DNA to upgrade!");
            return;
        }
        
        // Find a random plant and upgrade it
        GameObject[] plants = GameObject.FindGameObjectsWithTag("Plant");
        if (plants.Length > 0)
        {
            GameObject plant = plants[Random.Range(0, plants.Length)];
            PlantCombat combat = plant.GetComponent<PlantCombat>();
            if (combat != null)
            {
                dna.UpgradePlant(combat);
            }
        }
    }
}
