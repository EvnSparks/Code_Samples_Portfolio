using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("--------- Audio Source ---------")]
    // This will be implemented in future!!!
    //[SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("--------- Audio Clip ---------")]
    public AudioClip buttonPress;
    public AudioClip aletheiaSwitch;
    public AudioClip objectFound;
    public AudioClip buttonExit;
    public AudioClip bookOpen;
    public AudioClip bookClose;


    public void Start()
    {
        // MusicSource.clip = background;
        // MusicSource.play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

}
