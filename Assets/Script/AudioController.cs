using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [Range(0, 1)]
    public float musicVolume;
    [Range (0, 1)]
    public float soundVolume;

    public AudioSource musicAus;
    public AudioSource soundAus;

    public AudioClip[] BackgroundMusic;
    public AudioClip rightAnswer;
    public AudioClip lose;
    public AudioClip win;

    private void Awake()
    {
        MakeSingleTon();
    }

    // Start is called before the first frame update
    void Start()
    {
        PlayBackgroundMusic();
    }

    // Update is called once per frame
    private void Update()
    {
        if(soundAus && musicAus)
        {
            soundAus.volume = soundVolume;
            musicAus.volume = soundVolume;
        }
    }

    public void StopMusic()
    {
        if (musicAus)
        {
            musicAus.Stop();
        }
    }

    public void PlaySound(AudioClip sound)
    {
        if(soundAus && sound)
        {
            soundAus.volume = soundVolume;
            soundAus.PlayOneShot(sound);
        }
    }

    public void PlayBackgroundMusic()
    {
        if(soundAus && BackgroundMusic != null && BackgroundMusic.Length > 0)
        {
            int randIndex = Random.Range(0, BackgroundMusic.Length);

            if (BackgroundMusic[randIndex])
            {
                musicAus.clip = BackgroundMusic[randIndex];
                musicAus.volume = musicVolume;
                musicAus.Play();
            }
        }
    }

    public void PlayRightSound()
    {
        PlaySound(rightAnswer);
    }

    public void PlayloseSound()
    {
        PlaySound(lose);
    }

    public void PlaywinSound()
    {
        PlaySound(win);
    }

    void MakeSingleTon()
    {
        if(Instance == null)
        {
            Instance = this;
        }else
        {
            Destroy(gameObject);
        }
    }
}
