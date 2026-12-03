using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerUI : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    public TextMeshProUGUI timeTxt;
    public Image timerFillImage;
    public TextMeshProUGUI addedTimeText;
    private Sequence _addedTimeSequence;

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

    public void SetTime(float startTime,float time)
    {
       timerFillImage.DOFillAmount(time/startTime, .1f);
       timeTxt.text = Mathf.Round(time).ToString();
    }

    public void AddTimeAnim(int time)
    {
        // Önceki animasyon sürüyorsa, yazýyý temizlemeden durdur.
        _addedTimeSequence?.Kill(complete: false);

        RectTransform rect = addedTimeText.rectTransform;
        float startX = UnityEngine.Random.Range(-120f, 120f);

        // Inspector'daki Pos X ve Pos Y alanlarýný ayarla.
        rect.anchoredPosition = new Vector2(startX, -1250f);
        rect.localScale = Vector3.one * 0.4f;
        addedTimeText.text = $"+{time}";

        float duration = 0.8f;
        float riseDistance = 200f;
        float targetY = rect.anchoredPosition.y + riseDistance;

        _addedTimeSequence = DOTween.Sequence();

        _addedTimeSequence.Append(
            rect.DOAnchorPosY(targetY, duration).SetEase(Ease.OutQuad)
        );

        _addedTimeSequence.Join(
            rect.DOScale(Vector3.one, duration).SetEase(Ease.OutQuad)
        );

        _addedTimeSequence.OnComplete(() =>
        {
            addedTimeText.text = string.Empty;
            _addedTimeSequence = null;
        });
    }
}
