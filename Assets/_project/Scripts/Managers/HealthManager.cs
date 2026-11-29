using System.Collections;
using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public float DamageBlockerDelay;
    public bool isTouchable;
    public bool canHeal = true;
    public Color damageColor;
    public int curHealth;
    protected virtual void Awake()
    {
        isTouchable = true;
        canHeal = true;
    }
    public void InitHealth(int value)
    {
        curHealth = value;
    }
    public virtual void TakeDamage(int value)
    {
        if (curHealth <= 0) return;
        if (!isTouchable) return;
        curHealth -= value;
        gameDirector.uiManager.healthUI.UpdateHealthTMP(curHealth);
        isTouchable = false;
        gameDirector.fxManager.ApplyDamageColorFX(gameObject, damageColor);
        gameDirector.fxManager.PlayPlayerBleedingPS(gameObject.transform.position);
        if (curHealth >= 1) 
            gameDirector.audioManager.PlayDamageAudio();
        if (curHealth <= 0)
        {
            Die();
        }
        StartCoroutine(DamageCountDown(DamageBlockerDelay));
    }
    public void KillInstantly()
    {
        curHealth = 0;
        gameDirector.Lose();
    }
    public void Die()
    {
        gameDirector.Lose();
    }
    public void AddHealth(int value)
    {
        curHealth += value;
        canHeal = false;
        StartCoroutine(HealCountDown(1f));
    }
    public IEnumerator DamageCountDown(float delay)
    {
        yield return new WaitForSeconds(delay);
        isTouchable = true;
    }
    public IEnumerator HealCountDown(float delay)
    {
        yield return new WaitForSeconds(delay);
        canHeal = true;
    }
}
