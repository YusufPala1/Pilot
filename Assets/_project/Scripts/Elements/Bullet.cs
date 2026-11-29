using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameDirector gameDirector;
    public float speed;
    private Coroutine _coroutine;
    private void Awake()
    {
        
        gameDirector = FindAnyObjectByType<GameDirector>();
    }
    private void OnEnable()
    {
        _coroutine = StartCoroutine(CountDown(3f));

    }
    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
        if ( _coroutine != null ) StopCoroutine( _coroutine);
        
    }
    private void Update()
    {
        UpdateSpeedByTime();

        transform.position += speed * Time.deltaTime * Vector3.left ;
        if(gameObject.activeInHierarchy && gameDirector.isGameOver)
        {
            gameObject.SetActive(false);
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();
            playerHealth.TakeDamage(1);
        }
        else if(collision.gameObject.CompareTag("Wall"))
        {
            gameDirector.fxManager.PlayBulletCollisionPS(collision.contacts[0].point);
        }
        gameObject.SetActive(false);

    }
    public void Shoot(Vector2 direction, float bulletSpeed)
    {
        rb.linearVelocity = direction.normalized * bulletSpeed;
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
    IEnumerator CountDown(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.SetActive(false);
    }
}
