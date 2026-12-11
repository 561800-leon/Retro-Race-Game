
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public Sound[] sounds;

    public float musicVolume, sfxVolume;

    void Awake()
    {
        // Check for duplicate AudioManagers first
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Create AudioSources
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();

            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.outputAudioMixerGroup = s.mixerGroup;

            s.source.playOnAwake = false;
            s.source.spatialBlend = 0f;

            if (s.name == "BackgroundMusic")
            {
                s.source.loop = true;
            }
        }

        // Load saved volume settings
        musicVolume = PlayerPrefs.GetFloat("musicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1f);

        // Play background music
        Play("BackgroundMusic");
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning("Sound " + name + " not found!");
            return;
        }

        if (s.source == null)
        {
            Debug.LogError("AudioSource missing for " + name);
            return;
        }

        if (s.clip == null)
        {
            Debug.LogError("AudioClip missing for " + name);
            return;
        }

        Debug.Log("Playing: " + name);
        Debug.Log("Mixer Group: " + s.source.outputAudioMixerGroup);

        s.source.Play();
    }

    public void ChangeAudioSourceVolume(string name, float vol)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning("Sound " + name + " not found!");
            return;
        }

        s.source.volume = vol;
    }
}
