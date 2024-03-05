using System;
using System.IO;
using EnhancedUI.EnhancedScroller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatesCell : EnhancedScrollerCellView
{
    [SerializeField] private TextMeshProUGUI txtStates;
    [SerializeField] private Button btnStates;

    private StageData _stage;
    private Action<int> _stageInk;

    private void Start()
    {
        btnStates.onClick.AddListener(StatesClick);
    }

    public void ShowView(StageData stageData, Action<int> stageInk)
    {
        _stage = stageData;
        _stageInk = stageInk;
        txtStates.SetText(stageData.id.ToString());
    }

    private void StatesClick()
    {
        _stageInk.Invoke(_stage.id);
    }
}