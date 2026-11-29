using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI skorTMP;
    public CanvasGroup canvasGroup;
    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));

    }
    public void UpdateSkor(int skor)
    {
        skorTMP.text = skor.ToString();
    }
}
