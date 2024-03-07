using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WinLevel : MonoBehaviour
{
    [SerializeField] private Button btnContinue, btnBackHome;
    private ScreenManager _screenManager;
    private readonly GameModel _gameModel = GameModel.Instance;
    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnContinue.onClick.AddListener(Continue);
        btnBackHome.onClick.AddListener(BackHome);
    }

    private void Continue()
    {
        gameObject.Hide();

        var levelInStage = StageLevels.Find(s => s.levelStage == _gameModel.stagePlay).levelData;
        var levelData = levelInStage.Find(l => l.level == _gameModel.levelPlay);
        levelData.edges.ForEach(e => e.isConnect = false);
        Signals.Get<LoadLevel>().Dispatch(levelData);
    }
    private void BackHome()
    {
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.Home);
        Signals.Get<ReloadSignals>().Dispatch();
    }
}