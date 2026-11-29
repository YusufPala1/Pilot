using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameDirector gameDirector;
    private Level _currentLevel;
    public Player player;
    [Header("Prefabs")]
    public Level levelPrefab;
    private void Update()
    {
        if (!gameDirector.isGameOver && gameDirector.isPlayerTouchScreen)
        {
            _currentLevel.BlockGenerator();

        }
    }
    public void RestartLevelManager()
    {
        ClearAssets();
        DeleteCurrentLevel();
        CreateNewLevel();
        
    }
    public void CreateNewLevel()
    {
        _currentLevel = Instantiate(levelPrefab);
        _currentLevel.transform.position = Vector3.zero;
        player.gameObject.SetActive(true);
        
        
    }
    public void DeleteCurrentLevel()
    {
        if(_currentLevel != null)
        {
            Destroy(_currentLevel.gameObject);
        }
    }
    public void ClearAssets()
    {
        for(int i = 0; i < gameDirector.listManager.Type1.Count; i++)
        {
            if (gameDirector.listManager.Type1[i].gameObject.activeInHierarchy)
                gameDirector.listManager.Type1[i].gameObject.SetActive(false);
            else
                continue;
        }
        for (int i = 0; i < gameDirector.listManager.Type2.Count; i++)
        {
            if (gameDirector.listManager.Type2[i].gameObject.activeInHierarchy)
                gameDirector.listManager.Type2[i].gameObject.SetActive(false);
            else
                continue;
        }
        for (int i = 0; i < gameDirector.listManager.Bullets.Count; i++)
        {
            if (gameDirector.listManager.Bullets[i].gameObject.activeInHierarchy)
                gameDirector.listManager.Bullets[i].gameObject.SetActive(false);
            else
                continue;
        }
    }
}
