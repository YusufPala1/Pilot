using DG.Tweening;
using TMPro;
using UnityEngine;

public class StartConditionUI : MonoBehaviour
{
    public UIManager uiManager;
    public CanvasGroup canvasGroup;
    public TextMeshProUGUI tapToPlayTMP;
    public Vector3 initScale;
    private void Awake()
    {
        initScale = tapToPlayTMP.transform.localScale;
    }
    public void Show(float delay)
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1, .2f).SetDelay(delay);
    }
    public void Hide()
    {
        canvasGroup.DOFade(0, .2f).OnComplete(() => gameObject.SetActive(false));

    }
    
    public void TouchTheScreenButtonPressed()
    {
        uiManager.TouchTheScreenButtonPressed();
    }
   
}
