using DG.Tweening;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public GameDirector gameDirector;
    public AudioSource FailAudio;
    public AudioSource DamageAudio;
    public AudioSource JumpAudio;
    public AudioSource MenuMusic;

    public void PlayFailAudio()
    {
        FailAudio.Stop();
        FailAudio.Play();
    }
    public void PlayJumpAudio()
    {
        JumpAudio.Stop();
        JumpAudio.Play();
    }
    public void PlayDamageAudio()
    {
        DamageAudio.Stop();
        DamageAudio.Play();
    }
    public void PlayMusic()
    {
        StopMusic();
        StopMenuMusic();
        int randomMusic = Random.Range(0, 3);
        gameDirector.listManager.Musics[randomMusic].Play();
        gameDirector.listManager.Musics[randomMusic].DOKill();
        gameDirector.listManager.Musics[randomMusic].DOFade(.3f,.5f);

    }
    public void StopMusic()
    {
        for(int i = 0; i < gameDirector.listManager.Musics.Count; i++)
        {
            gameDirector.listManager.Musics[i].DOKill();
            gameDirector.listManager.Musics[i].DOFade(0f, 0.5f).OnComplete(()=> gameDirector.listManager.Musics[i].Stop());
        }
    }
    public void PlayMenuMusic()
    {
        MenuMusic.Stop();
        MenuMusic.Play();
        MenuMusic.DOKill();
        MenuMusic.DOFade(.5f,.5f);
    }
    public void StopMenuMusic()
    {
        MenuMusic.DOKill();
        MenuMusic.DOFade(0,.5f).OnComplete(()=>MenuMusic.Stop());
    }

}
