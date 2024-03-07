using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private Button btnLevel;
    [SerializeField] private Image imgComplete, imgStar, imgLock, imgPlay;

    private Action<LevelData> _loadLevel;
    private LevelData _level;
    private bool _isUnLock;

    private void Start()
    {
        btnLevel.onClick.AddListener(LoadLevel);
    }

    public void ShowLevel(LevelData level, Action<LevelData> loadLevel)
    {
        _level = level;
        _loadLevel = loadLevel;
        txtLevel.SetText($"Level {level.level}");
        imgComplete.gameObject.SetActive(level.isComplete);
        imgStar.gameObject.SetActive(level.isComplete);
        _isUnLock = level.level == 0 || level.isUnLock;
        imgLock.gameObject.SetActive(!_isUnLock);
        imgPlay.gameObject.SetActive(!level.isComplete && _isUnLock);
    }

    private void LoadLevel()
    {
        GameModel.Instance.levelPlay = _level.level;
        if(!_isUnLock) return;
        _loadLevel.Invoke(_level);
    }
}