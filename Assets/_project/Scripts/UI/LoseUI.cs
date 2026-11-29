using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI skorTMP;
    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.DOKill();
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
        skorTMP.text ="Last Skor : " + uiManager.gameDirector.skorManager.currentSkor.ToString();
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));
    }
    public void TryAgainButtonPressed()
    {
        uiManager.TryAgainButtonPressed();
        Hide();
    }
}
