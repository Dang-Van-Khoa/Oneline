using System;
using System.Collections;
using System.Collections.Generic;
using LuaFramework;
using UnityEngine;

public class Sound
{
    private static string SoundPath = "Sounds/";

    public const string TouchDraw = "touchDraw";
    public const string Win = "win";
    public const string ButtonClick = "button_click";

    public static void LoadSound(string soundName, Action<AudioClip> onComplete)
    {
        Executors.RunOnCoroutineNoReturn(ILoadSound(soundName, onComplete));
    }
    
    private static IEnumerator ILoadSound(string soundName, Action<AudioClip> onComplete)
    {
        var request = Resources.Load<AudioClip>($"{SoundPath}{soundName}");
        Debug.Log($"{SoundPath}{soundName}");
        yield return request;
        onComplete.Invoke(request);
    }
}