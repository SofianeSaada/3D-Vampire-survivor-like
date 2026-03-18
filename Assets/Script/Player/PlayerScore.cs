using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private int currentScore = 0;
    [SerializeField] private int pointsPerKill = 1;
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddKillPoints()
    {
        AddScore(pointsPerKill);
    }

    private void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();
    }

    public void RemoveScore(int amount)
    {
        currentScore -= amount;
        if (currentScore < 0)
        {
            currentScore = 0;
        }
        UpdateScoreUI();
    }

    public bool CanAfford(int cost)
    {
        return currentScore >= cost;
    }

    public bool TryBuy(int cost)
    {
        if (CanAfford(cost))
        {
            RemoveScore(cost);
            return true;
        }
        else
        {
            return false;
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = currentScore.ToString();
        }
    }

    public int GetScore() => currentScore;
}