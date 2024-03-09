using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ChooseStates : MonoBehaviour, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellView;
    [SerializeField] private ChooseLevel chooseLevel;
    [SerializeField] private Button btnBack;

    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;
    private List<StageData> _statesData = new List<StageData>();
    private readonly GameModel _gameModel = GameModel.Instance;

    private void Awake()
    {
        scroll.Delegate = this;
    }

    private void Start()
    {
        btnBack.onClick.AddListener(BackClick);
    }

    private void BackClick()
    {
        gameObject.Hide();
    }

    public void ShowStage()
    {
        gameObject.Show();
        _statesData = new List<StageData>();
        foreach (var s in StageLevels)
        {
            var totalComplete = s.levelData.Count(l => l.isComplete);
            _statesData.Add(new StageData(s.levelStage, s.levelData.Count, totalComplete, s.name, s.isUnLock));
        }

        var stagePlay = _gameModel.stagePlay == 0 ? 0 : Mathf.CeilToInt(_gameModel.stagePlay + (_gameModel.stagePlay * 8f) / _statesData.Count);
        var scrollTo = _statesData.Count - _gameModel.stagePlay <= 8 ? 1 : (float)(stagePlay) / _statesData.Count;
        scroll.ReloadData(scrollTo);
    }
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _statesData.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        return 100f;
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        var cell = scroller.GetCellView(cellView);
        cell.Cast<StatesCell>().ShowView(_statesData[dataIndex], ShowLevel);
        return cell;
    }

    private void ShowLevel(int stage)
    {
        gameObject.Hide();
        GameModel.Instance.stagePlay = stage;
        chooseLevel.ShowLevel(stage);
    }
}

public class StageData
{
    public int levelStage;
    public int levelInStage;
    public int totalLevelComplete;
    public string name;
    public bool isUnLock;

    public StageData(int levelStage, int levelInStage, int totalLevelComplete, string name, bool isUnLock)
    {
        this.levelStage = levelStage;
        this.levelInStage = levelInStage;
        this.totalLevelComplete = totalLevelComplete;
        this.name = name;
        this.isUnLock = isUnLock;
    }
}