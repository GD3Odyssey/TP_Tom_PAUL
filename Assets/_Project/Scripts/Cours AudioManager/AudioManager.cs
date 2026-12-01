
using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    public static AudioManager Instance => instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (instance != null)
            return;

        GameObject go = new GameObject("AudioManager)");
        instance = go.AddComponent<AudioManager>();
        DontDestroyOnLoad(go);
    }

    [Serializable]
    public struct Volumes
    {
        public float globalVolume;
        public float sfxsVolume;
        public float musicVolume;
        public float ambientVolume;
    }
    private Volumes volumes;

    [Serializable]
    public struct Sources
    {
        public AudioSource sfxs;
        public AudioSource music;
        public AudioSource ambient;
        public AudioSource others;
    }
    private Sources sources;

    private void Awake()
    {
        volumes = new Volumes();
        volumes.globalVolume = 1f;
        volumes.sfxsVolume = 1f;
        volumes.musicVolume = 1f;
        volumes.ambientVolume = 1f;

        sources = new Sources();

        GameObject goSFXs = new GameObject("Audio SFXs");
        goSFXs.transform.parent = this.transform;
        sources.sfxs = goSFXs.AddComponent<AudioSource>();

        GameObject goMusic = new GameObject("Audio Music");
        goMusic.transform.parent = this.transform;
        sources.music = goMusic.AddComponent<AudioSource>();

        GameObject goAmbient = new GameObject("Audio Ambient");
        goAmbient.transform.parent = this.transform;
        sources.ambient = goAmbient.AddComponent<AudioSource>();
    }

    public void PlayMusic(AudioClip clipAudio)
    {
        sources.music.clip = clipAudio;
        sources.music.loop = true;
        sources.music.volume = volumes.globalVolume * volumes.musicVolume;
        sources.music.Play();
        sources.sfxs.PlayDelayed(1f);

        AudioClip clip = null;
        sources.sfxs.PlayOneShot(clip, volumes.globalVolume * volumes.sfxsVolume);

        
    }
}
