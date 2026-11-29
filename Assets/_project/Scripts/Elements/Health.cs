using Unity.VisualScripting;
using UnityEngine;

public class Health : HealthManager
{
    public int initHealth;
    protected override void Awake()
    {
        base.Awake();
        InitHealth(initHealth);
    }
    public void ResetHealth()
    {
        InitHealth(initHealth);
        isTouchable = true;
    }
    public override void TakeDamage(int value)
    {
        base.TakeDamage(value);
    }
   
    
}
