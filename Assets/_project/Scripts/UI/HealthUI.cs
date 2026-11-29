using DG.Tweening;
using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI healthTMP;
    public UIManager uiManager;

    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));

    }
    public void UpdateHealthTMP(int value)
    {
        healthTMP.text = value.ToString();
    }
}
