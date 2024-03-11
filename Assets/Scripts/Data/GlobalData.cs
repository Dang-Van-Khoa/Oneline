using System;
using UnityEngine;

public class GlobalData : MonoBehaviour
{
    private readonly GameModel _gameModel = GameModel.Instance;
    private static GlobalData _ins;

    public static GlobalData Ins
    {
        get
        {
            if (_ins == null) _ins = FindObjectOfType<GlobalData>();
            return _ins;
        }
    }

    public StageLevelData stageLevelData;
    public FlashPanel flashPanel;

    private void Awake()
    {
        stageLevelData.LoadLevel();
        CheckNewDay();
    }

    private void CheckNewDay()
    {
        var now = DateTime.Now;
        if (PlayerPrefs.HasKey(LineKey.NEW_DAY_LOGIN))
        {
            if(PlayerPrefs.GetInt(LineKey.NEW_DAY_LOGIN) != now.Day)
            {
                _gameModel.hintFree++;
                PlayerPrefs.SetInt(LineKey.NEW_DAY_LOGIN, now.Day);
            }
        }
        else
        {
            _gameModel.hintFree++;
            PlayerPrefs.SetInt(LineKey.NEW_DAY_LOGIN, now.Day);
        }
    }
}