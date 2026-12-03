using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MagnetButtonUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image cooldownFill;
    [SerializeField] private TMP_Text status;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetCharge(float fill, int seconds, bool ready, bool hasSpace, bool hasTarget)
    {
        button.interactable = ready;
        cooldownFill.fillAmount = fill;

        if (seconds > 0)
            status.SetText("{0}", seconds);
        else if (!hasSpace)
            status.text = "DOLU";
        else
            status.text = hasTarget ? "HAZIR" : "HEDEF YOK";
    }
}
