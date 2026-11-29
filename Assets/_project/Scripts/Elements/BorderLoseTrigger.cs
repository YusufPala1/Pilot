using UnityEngine;

public class BorderLoseTrigger : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision == null) return;
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if(playerHealth != null)
            {
                playerHealth.KillInstantly();
            }
        }
    }
}
