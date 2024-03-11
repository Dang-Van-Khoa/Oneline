using System;
using System.Collections.Generic;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [SerializeField] private List<ScreenName> screenNames = new List<ScreenName>();
    public const string Home = "home";
    public const string GamePlay = "game_play";

    private static ScreenManager instance;

    public static ScreenManager Instance
    {
        get
        {
            if (instance != null) return instance;
            instance = FindObjectOfType<ScreenManager>();
            DontDestroyOnLoad(instance);

            return instance;
        }
    }

    public void LoadScreen(string names, Action load)
    {
        foreach (var s in screenNames)
        {
            if (s.name == names)
            {
                this.ShowFlashWithCallBack(() =>
                {
                    s.screen.Show();
                    load.Invoke();
                });
            }
            else
            {
                s.screen.SetActive(s.name == names);
            }
        }
    }
}
[Serializable]
public class ScreenName
{
    public string name;
    public GameObject screen;
}