using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private Slider musicSlider; 
    [SerializeField] private Slider sfxSlider; 
    
    [SerializeField] private AudioSource musicSource; 
    [SerializeField] private AudioSource SFXSource;

    public float backgroundMusicVolume; 
    public float SFXVolume; 
    
    public AudioClip dayBGMusic; 
    public AudioClip ghostAttackBGMusic; 
    public AudioClip ghost; 
    public AudioClip footSteps; 
    public AudioClip click; 
    public AudioClip pupsi; 
    public AudioClip gameOver; 
    public AudioClip happyCat;
    public AudioClip itsDay;
    public AudioClip textBlendInNight;
    public AudioClip textBlendInDay;

    private void Awake()
    {
        if (!Instance)
            Instance = this; 
        else 
            Destroy(gameOver);


        musicSlider.onValueChanged.AddListener (delegate { SetMusicVolume();});
        sfxSlider.onValueChanged.AddListener (delegate { SetSoundVolume();});
    }

    void Start()
    {
        musicSource.clip = dayBGMusic; 
        musicSource.Play();
    }

    public void PlayMusic(AudioClip music)
    {
        musicSource.clip = music; 
        musicSource.Play();
    }

    public void PlaySFX(AudioClip SFX)
    {
        SFXSource.clip = SFX;
        SFXSource.Play(); 
    }

    public void SetSoundVolume()
    {
        SFXSource.volume = sfxSlider.value; 
    }
    
    public void SetMusicVolume()
    {
        musicSource.volume = musicSlider.value; 
    }
}
