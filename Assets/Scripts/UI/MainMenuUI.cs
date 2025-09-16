using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour {
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake() {
        playButton.onClick.AddListener(() => {
            // Click
            Loader.Load(Loader.Scene.GameScene);
            SceneManager.LoadScene(1);
        });
        
        quitButton.onClick.AddListener(() => {
            // Click
            Application.Quit();
        });

        Time.timeScale = 1.0f; 
    }


}

