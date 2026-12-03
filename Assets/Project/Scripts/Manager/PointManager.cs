using System;
using UnityEngine;

public class PointManager : MonoBehaviour
{
    public UIManager uiManager;

    private const string BestScoreKey = "BestScore";
    private int _points;
    

    public void RestartPoints()
    {
        _points = 0;
        uiManager.pointUI.pointText.text = _points.ToString();
    }
    [ContextMenu("Reset Best Score")]
    private void ResetBestScore()
    {
        PlayerPrefs.DeleteKey(BestScoreKey);
        PlayerPrefs.Save();
    }
    public int GetBestScore()
    {
        return PlayerPrefs.GetInt(BestScoreKey, 0);
    }

    public void SetFinalScore()
    {
        int bestScore = GetBestScore();
        if (_points > bestScore)
        {
            bestScore = _points;
            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }

        uiManager.gameOverUI.SetFinalScore(_points);
        uiManager.gameOverUI.SetBestScore(bestScore);
    }   
    public void AddDeliveryPoints(int collectableCount)
    {
        int earnedPoints = CalculateDeliveryPoints(collectableCount);

        _points += earnedPoints;

        uiManager.pointUI.pointText.text = _points.ToString();
        if (earnedPoints > 0)
        {
            uiManager.pointUI.PlayScoreBounce();
        }
        uiManager.gameOverUI.SetFinalScore(_points);
    }

    private int CalculateDeliveryPoints(int collectableCount)
    {
        switch (collectableCount)
        {
            case 1:
                return 1;

            case 2:
                return 2;

            case 3:
                return 4;

            case 4:
                return 6;

            case 5:
                return 8;

            case 6:
                return 11;

            default:
                return 0;
        }
    }
}