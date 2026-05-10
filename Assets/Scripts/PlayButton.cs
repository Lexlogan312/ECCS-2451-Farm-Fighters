using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    public Button playButton;

    void Start()
    {
        playButton.onClick.AddListener(OnPlayPressed);
    }

    void OnPlayPressed()
    {
        SceneManager.LoadScene("Story");
    }
}