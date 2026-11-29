using DG.Tweening;
using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    public UIManager uiManager;
    public TextMeshProUGUI timerTMP;
    public CanvasGroup canvasGroup;
    public void Show(float delay)
    {
        if (!uiManager.gameDirector.isPlayerTouchScreen) return;
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(()=>gameObject.SetActive(false));

    }
    public void UpdateTimerText()
    {

        int minutes = Mathf.FloorToInt(uiManager.gameDirector.timeManager.gameTime / 60f);
        int seconds = Mathf.FloorToInt(uiManager.gameDirector.timeManager.gameTime % 60f);
        timerTMP.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
