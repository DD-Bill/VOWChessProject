using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioScript : MonoBehaviour {

    public static AudioScript inst;

    public AudioSource adsBGM;
    public AudioSource adsSFX;

    public List<AudioClip> bgmClips;
    public AudioClip buttonHoverClip;
    public AudioClip buttonClickClip;
    public AudioClip ApplauseClip;

    private void Awake()
    {
        inst = this;
    }

}
