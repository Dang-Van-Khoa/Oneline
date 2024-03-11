using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChooseLevel : MonoBehaviour, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellView;
    [SerializeField] private ChooseStates chooseStates;
    [SerializeField] private Button btnBack;
    [SerializeField] private TextMeshProUGUI txtStage;
    private List<DoubleLevel> _doubleLevels;
    private List<LevelData> LevelData => GlobalData.Ins.stageLevelData.stageLevels.Find(s => s.levelStage == _stage).levelData;
    private readonly GameModel _gameModel = GameModel.Instance;
    private int _stage;
    private ScreenManager _screenManager;

    private void Awake()
    {
        _screenManager = ScreenManager.Instance;
        scroll.Delegate = this;
    }

    private void Start()
    {
        btnBack.onClick.AddListener(BackClick);
    }

    public void ShowLevel(int stage)
    {
        gameObject.Show();
        txtStage.SetText($"Stage {stage + 1}");
        _stage = stage;
        _doubleLevels = new List<DoubleLevel>();
        _gameModel.levelInState = LevelData.Count;

        foreach (var l in LevelData)
        {
            if (l.level % 2 != 0) continue;
            var dLv = new DoubleLevel( l, LevelData[l.level + 1]);
            _doubleLevels.Add(dLv);
        }

        var doubleLevelPlay = _gameModel.levelPlay <= 1 ? 0 : Mathf.CeilToInt((_gameModel.levelPlay) / 2f) + (Mathf.CeilToInt((_gameModel.levelPlay) / 2f) * 4 / _doubleLevels.Count);
        var scrollTo = _doubleLevels.Count - (int)_gameModel.levelPlay / 2 <= 4 ? 1 : (float)(doubleLevelPlay) / _doubleLevels.Count;
        Debug.Log(scrollTo);
        scroll.ReloadData(scrollTo);
    }

    private void BackClick()
    {
        gameObject.Hide();
        chooseStates.Show();
    }
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _doubleLevels.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 200f;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cell = scroller.GetCellView(cellView);
        cell.Cast<LevelCell>().ShowDoubleLevel(_doubleLevels[dataIndex], LoadLevel);
        return cell;
    }

    private void LoadLevel(LevelData levelData)
    {
        gameObject.Hide();
        levelData.edges.ForEach(e => e.isConnect = false);
        _screenManager.LoadScreen(ScreenManager.GamePlay, () =>
        {
            Signals.Get<LoadLevel>().Dispatch(levelData);
        });
    }
}

public class DoubleLevel
{
    public LevelData dataLevelChan, dataLevelLe;

    public DoubleLevel(LevelData dataLevelChan = null, LevelData dataLevelLe = null)
    {
        this.dataLevelChan = dataLevelChan;
        this.dataLevelLe = dataLevelLe;
    }
}