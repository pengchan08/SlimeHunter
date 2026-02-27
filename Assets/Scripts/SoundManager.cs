using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Effects")]
    public AudioClip levelUpClip;
    public AudioClip hitClip;
    public AudioClip buttonClip;

    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySFX(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void PlayLevelUp() => PlaySFX(levelUpClip);
    public void PlayHit() => PlaySFX(hitClip);
    public void PlayButton() => PlaySFX(buttonClip);
}
