using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    private void OnEnable()
    {
        GameManager.OnScoreChanged += UpdateScore;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= UpdateScore;
    }

    private void Start()
    {
        UpdateScore(0);
    }

    private void UpdateScore(int newScore)
    {
        scoreText.text = "Items: " + newScore;
    }
}
