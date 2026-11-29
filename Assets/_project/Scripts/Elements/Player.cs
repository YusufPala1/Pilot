using DG.Tweening;
using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameDirector gameDirector;
    public Rigidbody2D rb;
    public Color originalColor;
    private float ConstantXAxis;
    private void Awake()
    {
        originalColor = GetComponentInChildren<SpriteRenderer>().color;
        ConstantXAxis = transform.position.x;
    }
    private void Update()
    {
        var gameTime = gameDirector.timeManager.gameTime;
        if (gameTime % 30 < 0.2f && gameTime > 1)
        {
            Health playerHealth = GetComponentInChildren<Health>();
            if (!playerHealth.canHeal) return;
            playerHealth.AddHealth(1);
            gameDirector.uiManager.healthUI.UpdateHealthTMP(playerHealth.curHealth);
        }
        RepositionPlayer();

    }

    private void RepositionPlayer()
    {
        if (transform.position.x > ConstantXAxis)
        {
            if (transform.position.x - ConstantXAxis >= 0.1f)
            {
                transform.position += 4f * Time.deltaTime * Vector3.left;
            }

        }
        if (transform.position.x < ConstantXAxis)
        {
            if (transform.position.x - ConstantXAxis <= -0.1f)
            {
                transform.position += 4f * Time.deltaTime * Vector3.right;
            }

        }
    }

    public void ResetPlayer()
    {
        ResetPos();
        ResetScale();
    }
    public void SetPlayerConstrains()
    {
        if (!gameDirector.isPlayerTouchScreen)
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        else
        {
            rb.constraints = RigidbodyConstraints2D.None;
            rb.constraints = RigidbodyConstraints2D.FreezePositionX;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

    }
    private void ResetPos()
    {
        rb.linearVelocityY = 0;
        transform.position = new Vector3(-6.5f,0,0);
    }
    private void ResetScale()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision != null)
        {
            if (collision.CompareTag("CheckPointCollider"))
            {
                gameDirector.skorManager.AddSkor(1);
                if (!gameDirector.isGameOver)
                    gameDirector.fxManager.PlayCheckPointPS(transform.position);
                print(gameDirector.skorManager.currentSkor);
            }
        }
    }
    public void ScalePlayer()
    {

        ResetScale();
        transform.DOScale(0.1f, 0.2f);
    }
}
