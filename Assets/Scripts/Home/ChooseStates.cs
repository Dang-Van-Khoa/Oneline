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

    private List<StageData> _statesData = new List<StageData>();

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

    public void ShowStage(DirectoryInfo[] directoryInfos)
    {
        gameObject.Show();
        GameModel.Instance.maxStage = directoryInfos.Length;
        foreach (var d in directoryInfos)
        {
            _statesData.Add(new StageData(int.Parse(d.Name.Replace("lp", ""))));
        }

        _statesData = _statesData.OrderBy(s => s.id).ToList();
        scroll.ReloadData();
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
        var info = new DirectoryInfo($"{Application.dataPath}/Resources/lvls/lp{stage}");
        var dirInfo = info.GetFiles();
        GameModel.Instance.stagePlay = stage;
        chooseLevel.ShowLevel(dirInfo, stage);
    }
}

public class StageData
{
    public int id;

    public StageData(int id)
    {
        this.id = id;
    }
}