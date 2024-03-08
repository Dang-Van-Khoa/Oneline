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
    [SerializeField] private Image imgLock;
    [SerializeField] private TextMeshProUGUI txtProgressStage;

    private StageData _stage;
    private Action<int> _stageInk;
    private bool _isUnLock;

    private void Start()
    {
        btnStates.onClick.AddListener(StatesClick);
    }

    public void ShowView(StageData stageData, Action<int> stageInk)
    {
        _stage = stageData;
        _stageInk = stageInk;
        _isUnLock = stageData.levelStage == 0 || stageData.isUnLock;
        txtStates.SetText($"Stage {stageData.levelStage + 1}");
        txtProgressStage.SetText($"{stageData.totalLevelComplete/stageData.levelInStage}");
        imgLock.gameObject.SetActive(!_isUnLock);
    }

    private void StatesClick()
    {
        if(!_isUnLock) return;
        _stageInk.Invoke(_stage.levelStage);
    }
}