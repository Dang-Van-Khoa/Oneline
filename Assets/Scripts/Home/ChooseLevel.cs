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
        GameModel.Instance.levelInState = LevelData.Count;

        foreach (var l in LevelData)
        {
            if (l.level % 2 != 0) continue;
            var dLv = new DoubleLevel( l, LevelData[l.level + 1]);
            _doubleLevels.Add(dLv);
        }
        scroll.ReloadData();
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
        Signals.Get<LoadLevel>().Dispatch(levelData);
        _screenManager.LoadScreen(ScreenManager.GamePlay);
    }
}

public class Level
{
    public int level;
    public TextAsset txtLevel;

    public Level(int level, TextAsset txtLevel)
    {
        this.level = level;
        this.txtLevel = txtLevel;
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