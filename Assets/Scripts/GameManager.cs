using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static event Action<int> OnScoreChanged;

    private int score;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        Item.OnItemPicked += HandleItemPickup;
    }

    private void OnDisable()
    {
        Item.OnItemPicked -= HandleItemPickup;
    }

    private void HandleItemPickup(Item item)
    {
        score++;
        item.Collect();
        OnScoreChanged?.Invoke(score);
    }
}
