using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private CanvasGroup fadeCanvas;

    private void Start()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        fadeCanvas.alpha = 0;
        LeanTween.value(gameObject, 0, 1, 1f)
            .setOnUpdate((float val) => fadeCanvas.alpha = val);
    }

    private void OnPlayClicked()
    {
        LeanTween.value(gameObject, 1, 0, 0.5f)
            .setOnUpdate((float val) => fadeCanvas.alpha = val)
            .setOnComplete(() => SceneManager.LoadScene("Gameplay"));
    }

    private void OnQuitClicked()
    {
        Application.Quit();
    }
}
