using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Possibilities")]
    public float Type1Possible;
    [Header("Assignments")]
    private int doubleCounter = 0;
    private int singleCounter = 0;
    private float maxRange = .4f;
    public Block lastBlock;
    [Header("Settings")]
    public Vector2 BlockOffset;
    [Header("Lists")]
    private ListManager _lm;
    private LevelManager levelManager;
    private void Awake()
    {
        levelManager = FindAnyObjectByType<LevelManager>();
        _lm = levelManager.gameDirector.listManager;
        UpdateBlockPossibility();
    }
    private void Update()
    {
        UpdateXOffset();
        UpdateBlockPossibility();
    }
    public void BlockGenerator()
    {
        if (levelManager.gameDirector.timeManager.gameTime < 15)
        {
            maxRange = .4f;
        }
        else if(levelManager.gameDirector.timeManager.gameTime < 30)
        {
            maxRange = .55f;
        }
        else if (levelManager.gameDirector.timeManager.gameTime < 40)
        {
            maxRange = .65f;
        }
        if (lastBlock == null || (11f - lastBlock.transform.position.x >= BlockOffset.x))
        {
            SpawnNextPattern();
        }
    }

    private void SpawnNextPattern()
    {
        if (_lm == null) return;
        float TypeSelector = Random.value;
        if(TypeSelector <= Type1Possible)
        {
            float randomFloat = Random.value;
            if (randomFloat < 0.5f && singleCounter <= 3)
            {

                // --- Tekli Orta Blok ---
                Block midBlock = GetAvailableType1();
                if (midBlock == null) return;

                midBlock.transform.position = new Vector2(11f, 0f);
                midBlock.gameObject.SetActive(true);
                doubleCounter = 0;
                singleCounter++;
                lastBlock = midBlock;
            }
            else if (randomFloat >= .5f && doubleCounter <= 3)
            {

                // --- Çiftli Alt-Üst Blok ---
                Block topBlock = GetAvailableType1();
                if (topBlock == null) return;

                topBlock.transform.position = new Vector2(11f, Random.Range(3.2f - maxRange, 3.2f));
                topBlock.gameObject.SetActive(true);

                Block bottomBlock = GetAvailableType1();
                if (bottomBlock == null)
                {
                    lastBlock = topBlock;
                    return;
                }

                bottomBlock.transform.position = new Vector2(11f, Random.Range(-3.2f + maxRange, -3.2f));
                bottomBlock.gameObject.SetActive(true);

                singleCounter = 0;
                doubleCounter++;
                lastBlock = topBlock;
            }
        }
        else
        {
            if (Random.value > 0.5f)
            {
                Block topBlock = GetAvailableType2();
                topBlock.transform.position = new Vector2(11f,3.5f);
                topBlock.gameObject.SetActive(true);

                lastBlock = topBlock;
            }
            else
            {
                Block bottomBlock = GetAvailableType2();
                bottomBlock.transform.SetPositionAndRotation(new Vector2(11f, -3.5f), Quaternion.Euler(0, 0, 180));
                bottomBlock.gameObject.SetActive(true);

                lastBlock = bottomBlock;
            }
        }

    }
    public Block GetAvailableType1()
    {
        if(_lm.Type1.Count==0)return null;
        for(int i = 0; i < _lm.Type1.Count; i++)
        {
            if (!_lm.Type1[i].gameObject.activeInHierarchy)
            {
                return _lm.Type1[i];
            }
        }
        return null;
    }
    public Block GetAvailableType2()
    {
        if (_lm.Type2.Count == 0) return null;
        for (int i = 0; i < _lm.Type2.Count; i++)
        {
            if (!_lm.Type2[i].gameObject.activeInHierarchy)
            {
                return _lm.Type2[i];
            }
        }
        return null;
    }
    private void UpdateBlockPossibility()
    {
        if (levelManager.gameDirector.timeManager.gameTime < 15)
            Type1Possible = 1f;
        else if (levelManager.gameDirector.timeManager.gameTime < 40)
            Type1Possible = .75f;
        else if (levelManager.gameDirector.timeManager.gameTime < 75)
            Type1Possible = .50f;
        else if (levelManager.gameDirector.timeManager.gameTime < 110)
            Type1Possible = .35f;
    }
    private void UpdateXOffset()
    {
        if (levelManager.gameDirector.timeManager.gameTime < 20)
            BlockOffset.x = 6.5f;
        else if (levelManager.gameDirector.timeManager.gameTime < 40 )
            BlockOffset.x = 6f;
        else if (levelManager.gameDirector.timeManager.gameTime < 60 )
            BlockOffset.x = 5.5f;
        else if (levelManager.gameDirector.timeManager.gameTime < 100 )
            BlockOffset.x = 5f;
        else if (levelManager.gameDirector.timeManager.gameTime < 140 )
            BlockOffset.x = 4.5f;
        else
            BlockOffset.x = 4f;
    }
}
