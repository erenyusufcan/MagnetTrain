using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CollectablUI : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    public TextMeshProUGUI collectableText;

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
    public void SetCollectableCount(int fullSlotCount)
    {
       collectableText.text = "6/" + fullSlotCount.ToString();  
    }
}
