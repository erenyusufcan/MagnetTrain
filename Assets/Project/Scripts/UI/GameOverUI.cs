using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI bestScoreText;
    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
        _canvasGroup.DOFade(1f, .2f);
    }

    public void Hide()
    {
        _canvasGroup.DOFade(0f, 0.5f).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
    public void SetFinalScore(int score)
    {
        finalScoreText.text = score.ToString();
    }

    public void SetBestScore(int bestScore)
    {
        bestScoreText.text = $"BEST SCORE :  {bestScore}";
    }
}
