using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    private const string MusicParameter = "MusicVolume";
    private const string SfxParameter = "SFXVolume";
    private const string MusicVolumeKey = "Audio.MusicVolume";
    private const string SfxVolumeKey = "Audio.SFXVolume";
    private const float DefaultMusicVolume = 1f;
    private const float DefaultSfxVolume = 0.5f;
    private const float MinimumVolume = 0.0001f;
    private const float MutedDecibels = -80f;

    public static AudioManager instance;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip popSounds;
    public AudioClip GouttesSounds;

    [Header("Mixer")]
    public AudioMixer mixer;

    private bool isMuted;
    private float musicVolume = DefaultMusicVolume;
    private float sfxVolume = DefaultSfxVolume;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, DefaultMusicVolume));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, DefaultSfxVolume));
    }

    private void Start()
    {
        ApplyVolumes();

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void PlayPopSound()
    {
        if (isMuted || sfxSource == null || popSounds == null)
            return;

        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(popSounds);
    }

    public void PlayGoutteSound()
    {
        if (isMuted || sfxSource == null || GouttesSounds == null)
            return;

        SetRandomSFXPitch();
        sfxSource.PlayOneShot(GouttesSounds);
    }

    public void SetMusicVolume(float value, bool save)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyVolume(MusicParameter, musicVolume);
        if (save)
            SaveVolume(MusicVolumeKey, musicVolume);
    }

    public void SetSFXVolume(float value, bool save)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyVolume(SfxParameter, sfxVolume);
        if (save)
            SaveVolume(SfxVolumeKey, sfxVolume);
    }

    public void SetRandomSFXPitch()
    {
        if (sfxSource != null)
            sfxSource.pitch = Random.Range(1f, 1.02f);
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyVolumes();
    }

    public bool IsMuted()
    {
        return isMuted;
    }

    private void ApplyVolumes()
    {
        ApplyVolume(MusicParameter, musicVolume);
        ApplyVolume(SfxParameter, sfxVolume);
    }

    private void ApplyVolume(string parameter, float volume)
    {
        if (mixer == null)
            return;

        float decibels = isMuted
            ? MutedDecibels
            : Mathf.Log10(Mathf.Max(volume, MinimumVolume)) * 20f;

        mixer.SetFloat(parameter, decibels);
    }

    private static void SaveVolume(string key, float volume)
    {
        PlayerPrefs.SetFloat(key, volume);
        PlayerPrefs.Save();
    }
}
