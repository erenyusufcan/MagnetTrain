using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PointUI : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    public TextMeshProUGUI pointText;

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
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        });

    }
    public void PlayScoreBounce()
    {
        RectTransform rect = pointText.rectTransform;

        rect.DOKill(complete: true);
        rect.DOPunchAnchorPos(new Vector2(0f, 20f), 0.22f, vibrato: 1, elasticity: 0f);
    }
}
