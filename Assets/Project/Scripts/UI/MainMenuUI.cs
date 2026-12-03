using DG.Tweening;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    [SerializeField] private PointManager pointManager;
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private void OnEnable()
    {
        int bestScore = pointManager.GetBestScore();
        bestScoreText.text = $"BEST SCORE:  {bestScore}";
        bestScoreText.transform.parent.gameObject.SetActive(bestScore > 0);
    }

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, 0.5f);
    }

    public void Hide()
    {
        _canvasGroup.DOFade(0f, 0.5f).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }

    
}
