using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private Button btnLevel;

    private Action<TextAsset> _loadLevel;
    private Level _level;

    private void Start()
    {
        btnLevel.onClick.AddListener(LoadLevel);
    }

    public void ShowLevel(Level level, Action<TextAsset> loadLevel)
    {
        _level = level;
        _loadLevel = loadLevel;
        txtLevel.SetText($"Level {level.level}");
    }

    private void LoadLevel()
    {
        GameModel.Instance.levelPlay = _level.level;
        _loadLevel.Invoke(_level.txtLevel);
    }
}