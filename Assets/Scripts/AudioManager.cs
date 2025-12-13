using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("Audio Clips")]
    public AudioClip background;
    public AudioClip gameOver;
    public AudioClip explosion;
    public AudioClip shoot;

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySoundEfect(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    internal void Play(AudioClip clip)
    {
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }
}
