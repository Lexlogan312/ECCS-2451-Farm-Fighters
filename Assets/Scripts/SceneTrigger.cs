using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorwayExit : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "Farm";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}