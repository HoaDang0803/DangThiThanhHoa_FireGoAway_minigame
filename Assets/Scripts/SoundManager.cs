using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip bgM;
    public AudioClip click;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip waterfalling;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgM != null && musicSource != null)
        {
            musicSource.clip = bgM;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void StopBGM()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PlayClick()
    {
        if (click != null && sfxSource != null) sfxSource.PlayOneShot(click);
    }

    public void PlayWin()
    {
        if (win != null && sfxSource != null) sfxSource.PlayOneShot(win);
    }

    public void PlayLose()
    {
        if (lose != null && sfxSource != null) sfxSource.PlayOneShot(lose);
    }

    public void PlayWaterfalling()
    {
        if (waterfalling != null && sfxSource != null) sfxSource.PlayOneShot(waterfalling);
    }

}
