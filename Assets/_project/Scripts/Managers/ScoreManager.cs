using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public int currentSkor;
    public int highestScoreEver;
    public void ResetSkor()
    {
        currentSkor = 0;
        gameDirector.uiManager.scoreUI.UpdateSkor(currentSkor);

    }
    public void AddSkor(int skor)
    {
        currentSkor += skor;
        gameDirector.uiManager.scoreUI.UpdateSkor(currentSkor);
    }
}
