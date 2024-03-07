using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class ChooseLevel : MonoBehaviour, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellView;
    [SerializeField] private ChooseStates chooseStates;
    [SerializeField] private Button btnBack;
    private List<Level> _levels;
    private List<DoubleLevel> _doubleLevels;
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

    public void ShowLevel(FileInfo[] fileInfos, int stage)
    {
        gameObject.Show();
        _levels = new List<Level>();
        _doubleLevels = new List<DoubleLevel>();
        foreach (var f in fileInfos)
        {
            if(f.Extension == ".meta") continue;
            var lvl = Resources.Load<TextAsset>($"lvls/lp{stage}/{f.Name.Replace(".json", "")}");
            var lv = new Level(int.Parse(f.Name.Replace("lvl", "").Replace(".json", "")), lvl);
            _levels.Add(lv);
            _levels = _levels.OrderBy(l => l.level).ToList();
        }
        GameModel.Instance.levelInState = _levels.Count;

        foreach (var l in _levels)
        {
            if (l.level % 2 != 0) continue;
            var dLv = new DoubleLevel(l.level, l.txtLevel, _levels[l.level + 1].level, _levels[l.level + 1].txtLevel);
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

    private void LoadLevel(TextAsset txtLevel)
    {
        gameObject.Hide();
        Signals.Get<LoadLevel>().Dispatch(txtLevel);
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
    public int levelChan, levelLe;
    public TextAsset txtLevelChan, txtLevelLe;

    public DoubleLevel(int levelChan = 0, TextAsset txtLevelChan = null, int levelLe = 0, TextAsset txtLevelLe = null)
    {
        this.levelChan = levelChan;
        this.levelLe = levelLe;
        this.txtLevelChan = txtLevelChan;
        this.txtLevelLe = txtLevelLe;
    }
}