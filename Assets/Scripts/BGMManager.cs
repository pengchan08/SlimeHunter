using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    private AudioSource audioSource;

    public AudioClip mainBGM;
    public AudioClip bossBGM;
    
    void Start()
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

        audioSource = GetComponent<AudioSource>();
    }

    public void PlayMainBGM()
    {
        if (audioSource.clip == mainBGM) return;

        audioSource.Stop();
        audioSource.clip = mainBGM;
        audioSource.loop = true;
        audioSource.Play();
    }
    
    public void PlayBossBGM()
    {
        if (audioSource.clip == bossBGM) return;
        
        audioSource.Stop();
        audioSource.clip = bossBGM;
        audioSource.loop = true;
        audioSource.Play();
    }
}
