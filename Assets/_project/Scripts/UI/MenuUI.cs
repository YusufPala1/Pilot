using DG.Tweening;
using TMPro;
using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI highestScoreTMP;
    public void Show(float delay)
    {
        UpdateHighestScoreTMP(PlayerPrefs.GetInt("HighestScore",0));
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));

    }
    private void UpdateHighestScoreTMP(int value)
    {
        highestScoreTMP.text = "HIGHEST SCORE : " + (value+1);
    }
    public void PlayGameButtonPressed()
    {
        uiManager.PlayGameButtonPressed();
        Hide();
    }
}
