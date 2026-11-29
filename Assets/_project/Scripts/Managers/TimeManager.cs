using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float gameTime;
    public GameDirector gameDirector;
    public void ResetTimer()
    {
        gameTime = 0;
    }
    private void Update()
    {
        if (gameDirector.isPlayerTouchScreen)
        {
            gameTime += Time.deltaTime;
            gameDirector.uiManager.timerUI.UpdateTimerText();
        }
        

    }
}
