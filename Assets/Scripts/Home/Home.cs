using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Home : MonoBehaviour
{
    [SerializeField] private ChooseStates chooseStates;
    [SerializeField] private Button btnPlay, btnRate, btnChooseStage, btnSound, btnQuit;
    private readonly GameModel _gameModel = GameModel.Instance;
    private const string HomeBgColor = "#78B6EC";
    private ScreenManager _screenManager;
    [SerializeField] private Camera _camera;
    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnChooseStage.onClick.AddListener(LoadStates);
        btnQuit.onClick.AddListener(Quit);
        btnPlay.onClick.AddListener(PlayGame);
    }

    private void OnEnable()
    {
        this.WaitNewFrame(() =>
        {
            LoadCurrentLevel();
            _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
            this.WaitNewFrame(BgColorHome);
        });
    }

    private void LoadCurrentLevel()
    {
        var levelStageMax = StageLevels.Where(s => s.levelStage == 0 || s.isUnLock).Max(s => s.levelStage);
        var levelInStage = StageLevels.Find(s => s.levelStage == levelStageMax).levelData;
        var levelMax = levelInStage.Where(l => l.level == 0 || l.isUnLock).Max(l => l.level);
        var levelData = levelInStage.Find(l => l.level == levelMax);
        levelData.edges.ForEach(e => e.isConnect = false);
        _gameModel.levelInState = levelInStage.Count;
        
        _gameModel.maxStage = StageLevels.Count;
        Signals.Get<LoadLevelHome>().Dispatch(levelData);
    }

    [ContextMenu("loadcolor")]
    private void BgColorHome()
    {
        if (ColorUtility.TryParseHtmlString(HomeBgColor, out var newColor))
        {
            if (_camera != null)
            {
                _camera.backgroundColor = newColor;
                Debug.Log($"{newColor.a}:{newColor.b}:{newColor.r}");
            }
        }
    }

    private void PlayGame()
    {
        LoadCurrentLevel();
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.GamePlay);
        
    }
    private void LoadStates()
    {
        chooseStates.ShowStage();
    }

    private void Quit()
    {
        Application.Quit();
    }
}