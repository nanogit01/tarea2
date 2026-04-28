using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public AudioClip introMusic;
    public AudioClip loopMusic;

    [Range(0f, 1f)]
    public float musicVolume = 0.1f;
    private AudioSource introSource;
    private AudioSource loopSource;

    void Start()
    {
        introSource = gameObject.AddComponent<AudioSource>();
        loopSource = gameObject.AddComponent<AudioSource>();

        introSource.volume = musicVolume;
        loopSource.volume = musicVolume;

        introSource.clip = introMusic;
        loopSource.loop = false;
        introSource.playOnAwake = false;

        loopSource.clip = loopMusic;
        loopSource.loop = true;
        loopSource.playOnAwake = false;

        

        double startDSPTime = AudioSettings.dspTime;

        double introDuration = (double)introMusic.samples / introMusic.frequency;

        introSource.PlayScheduled(startDSPTime);

        loopSource.PlayScheduled(startDSPTime + introDuration);

    }
    void Update()
    {
        if(introSource != null && loopSource != null)
        {
            introSource.volume = musicVolume;
            loopSource.volume = musicVolume;

        }
    }
}
