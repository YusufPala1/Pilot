using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public StartConditionUI startConditionUI;
    public MenuUI menuUI;
    public LoseUI loseUI;
    public TimerUI timerUI;
    public ScoreUI scoreUI;
    public HealthUI healthUI;
    //InGameUIContains
    //Timer
    //Skor
    //-----------------
    //Lose-Menu-Pause UI
    //TheirSelf
    
    public void GameStarted()
    {
        loseUI.Hide();
        menuUI.Show(.5f);
        startConditionUI.Hide();
        gameDirector.audioManager.PlayMenuMusic();
    }
    
    public void DuringActiveGame()
    {
        timerUI.Show(.5f);
        scoreUI.Show(.5f);
        healthUI.Show(.5f);
    }
    public void DuringPassiveGame()
    {
        timerUI.Hide();
        healthUI.Hide();
        scoreUI.Hide();
    }
    public void PlayGameButtonPressed()
    {
        gameDirector.RestartGame();
        startConditionUI.Show(0.2f);
        InOutTMP(startConditionUI.tapToPlayTMP, startConditionUI.initScale, Ease.InOutSine, .9f);
    }
    public void TryAgainButtonPressed()
    {
        gameDirector.RestartGame();
    }
    public void TouchTheScreenButtonPressed()
    {
        gameDirector.isPlayerTouchScreen = true;
        startConditionUI.Hide();
        gameDirector.levelManager.player.SetPlayerConstrains();
        DuringActiveGame();
    }
    public void Lose()
    {
        DuringPassiveGame();
        gameDirector.levelManager.player.ScalePlayer();
        gameDirector.fxManager.PlayPlayerBleedingPS(gameDirector.levelManager.player.transform.position);

        DOVirtual.DelayedCall(0.2f, () => 
        {
            loseUI.Show(.2f); 
        }
        );
         
    }
    public void InOutTMP(TextMeshProUGUI TMP,Vector3 initScale,Ease easeType,float duration)
    {
        TMP.transform.DOKill();
        TMP.transform.localScale = initScale;
        TMP.transform.DOScale(initScale * 1.12f, duration).SetEase(easeType).SetLoops(-1, LoopType.Yoyo);
    }

}
