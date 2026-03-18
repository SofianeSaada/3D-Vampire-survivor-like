using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] Sound[] musicSounds, sfxSounds;
    [SerializeField] AudioSource musicSource, sfxSource;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] float defaultMusicVolume = 0.3f;
    [Range(0f, 1f)]
    [SerializeField] float defaultSfxVolume = 0.7f;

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
            return;
        }
    }

    private void Start()
    {
        InitializeAudio();
    }

    private void InitializeAudio()
    {
        musicSource.volume = defaultMusicVolume;
        sfxSource.volume = defaultSfxVolume;
        if(SceneManager.GetActiveScene().name == "MainMenu")
        {
            PlayMusic("menuTheme");
        }
        else { PlayMusic("Main_Theme"); }
    }

    public void PlayMusic(string name)
    {
        Sound s = Array.Find(musicSounds, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning("Music not found: " + name);
        }
        else
        {
            musicSource.clip = s.clip;
            musicSource.volume = defaultMusicVolume * s.volumeScale;
            musicSource.Play();
        }
    }

    public void PlaySfX(string name)
    {
        Sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s == null)
        {
            Debug.LogWarning("SFX not found: " + name);
        }
        else
        {
            sfxSource.PlayOneShot(s.clip, s.volumeScale);
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }
}