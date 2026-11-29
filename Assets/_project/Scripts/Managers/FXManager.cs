using DG.Tweening;
using UnityEngine;

public class FXManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public ParticleSystem BulletCollisionPS;
    public ParticleSystem PlayerDestroyPS;
    public ParticleSystem CheckPointPS;

    public void PlayBulletCollisionPS(Vector3 pos)
    {
        var newPS = Instantiate(BulletCollisionPS);
        newPS.transform.position = pos;
        newPS.Play();
    }
    public void PlayCheckPointPS(Vector3 pos)
    {
        var newPS = Instantiate(CheckPointPS);
        newPS.transform.position = pos;
        newPS.Play();
    }
    public void PlayPlayerBleedingPS(Vector3 pos)
    {
        var newPS = Instantiate(PlayerDestroyPS);
        newPS.transform.position = pos;
        newPS.Play();
    }
    public void ApplyDamageColorFX(GameObject _object,Color color,float duration = 0.1f)
    {
        SpriteRenderer sr = _object.GetComponentInChildren<SpriteRenderer>();
        if (sr == null) return;
        sr.DOKill(true);
        Color originalColor = gameDirector.levelManager.player.originalColor;
        sr.DOColor(color, duration).SetLoops(2, LoopType.Yoyo).OnComplete(() => sr.color = originalColor);
    }
}
