using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Block : MonoBehaviour
{
    public float speed;
    public GameDirector gameDirector;
    public BlockType blockType;
    private Coroutine _fireRoutine;
    private void Awake()
    {
        gameDirector = FindAnyObjectByType<GameDirector>();
    }
    private void OnEnable()
    {
        Vector2 fireDirection = transform.position.y < 0 ? Vector2.up : -Vector2.up;
        _fireRoutine = StartCoroutine(Fire(fireDirection));
    }
    private void OnDisable()
    {
        if (_fireRoutine != null) StopCoroutine(_fireRoutine);
    }
    IEnumerator Fire(Vector2 direction)
    {
        while (true)
        {
            FireBullet(direction);
            float delay = Random.Range(.7f, .9f);
            yield return new WaitForSeconds(delay);
        }
    }
    private void Update()
    {
        UpdateSpeedByTime();
        transform.position +=  speed * Time.deltaTime * Vector3.left;
        if(transform.position.x< -11) gameObject.SetActive(false);
        if(!gameObject.activeInHierarchy) transform.rotation = Quaternion.identity;
        if(gameObject.activeInHierarchy && gameDirector.isGameOver)
        {
            gameObject.SetActive(false);
        }
        
    }
    private void FireBullet(Vector2 direction)
    {
        Bullet currentBullet = GetAvailableBullets();
        if (currentBullet == null) return;

        currentBullet.transform.position = transform.position;
        currentBullet.gameObject.SetActive(true);
        currentBullet.Shoot(direction,6f);

    }
    public Bullet GetAvailableBullets()
    {
        for(int i = 0; i < gameDirector.listManager.Bullets.Count; i++)
        {
            if (!gameDirector.listManager.Bullets[i].gameObject.activeInHierarchy)
            {
                return gameDirector.listManager.Bullets[i];
            }
        }
        return null;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            playerHealth.TakeDamage(1);
        }
    }
    private void UpdateSpeedByTime()
    {
        if (gameDirector.timeManager.gameTime < 45)
        {
            speed = 10f;
        }
        else if (gameDirector.timeManager.gameTime < 120)
        {
            speed = 11.5f;
        }
        else
        {
            speed = 12.75f;
        }

    }
}

public enum BlockType
{
    Normal,
    Shooter
}