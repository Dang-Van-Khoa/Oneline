using System;
using LuaFramework;
using UnityEngine;
using UnityEngine.Serialization;

public class SoundManager : MonoBehaviour
{
    private static SoundManager _Instance;
    private static bool isLoadedIns;
    public bool isOpenSound;

    public static SoundManager Instance
    {
        get
        {
            if (!isLoadedIns)
            {
                _Instance = FindObjectOfType<SoundManager>();
                isLoadedIns = true;
            }

            return _Instance;
        }
    }

    [SerializeField] private AudioSource audioSourceGame;

    public void PlayGameSound(string nameSound)
    {
        Sound.LoadSound(nameSound, c =>
        {
            if (c == null) return;
            Debug.Log(c.name);
            audioSourceGame.mute = false;
            audioSourceGame.loop = false;
            audioSourceGame.clip = c;
            audioSourceGame.Play();
        });
    }

    public void SoundOnOff()
    {
        isOpenSound = !isOpenSound;
        audioSourceGame.volume = isOpenSound ? 0 : 1;
    }

    public void StopSoundGame()
    {
        audioSourceGame.Stop();
    }
}