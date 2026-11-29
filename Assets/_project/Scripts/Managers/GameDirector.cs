using System;
using System.Net.Sockets;
using Unity.VisualScripting;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    public LevelManager levelManager;
    public FXManager fxManager;
    public UIManager uiManager;
    public TimeManager timeManager;
    public ListManager listManager;
    public ScoreManager skorManager;
    public AudioManager audioManager;
    public HealthManager healthManager;
    public bool isAdminMode;
    public bool isGameOver = false;
    public bool isPlayerTouchScreen;
    
    

    private void Awake()
    {
        isPlayerTouchScreen = false;
    }
    private void Start()
    {
        
        uiManager.GameStarted();

       
    }
    private int GetHighestScoreEver(int lastScore)
    {
        int previousHighestScore = PlayerPrefs.GetInt("HighestScore",0);
        int highestScore = Mathf.Max(previousHighestScore, lastScore);
        PlayerPrefs.SetInt("HighestScore", highestScore);
        PlayerPrefs.Save();

        return highestScore;
    }
    private void Update()
    {
        if (isAdminMode)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
        }
    }

    public void RestartGame()
    {
        isGameOver = false;
        audioManager.PlayMusic();
        skorManager.ResetSkor();
        timeManager.ResetTimer();
        levelManager.RestartLevelManager();
        levelManager.player.ResetPlayer();
        levelManager.player.SetPlayerConstrains();
        levelManager.player.GetComponent<Health>().ResetHealth();
        uiManager.healthUI.UpdateHealthTMP(levelManager.player.GetComponent<Health>().curHealth);
        uiManager.DuringActiveGame();
    }
    public void Lose()
    {
        if (isGameOver == true) return;
        isGameOver = true;
        audioManager.StopMusic();
        audioManager.PlayFailAudio();
        uiManager.Lose();
        PlayerPrefs.SetInt("LastScore", skorManager.currentSkor);
        skorManager.highestScoreEver = GetHighestScoreEver(skorManager.currentSkor);
    }
}
