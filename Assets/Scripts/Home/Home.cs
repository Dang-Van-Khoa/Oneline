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
    [SerializeField] private Image imgOffSound;
    private readonly GameModel _gameModel = GameModel.Instance;
    private const string HomeBgColor = "#78B6EC";
    private ScreenManager _screenManager;
    [SerializeField] private Camera _camera;
    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;
    private SoundManager _soundManager;

    private void Start()
    {
        _soundManager = SoundManager.Instance;
        _screenManager = ScreenManager.Instance;
        btnChooseStage.onClick.AddListener(LoadStates);
        btnQuit.onClick.AddListener(Quit);
        btnPlay.onClick.AddListener(PlayGame);
        btnSound.onClick.AddListener(SoundOnOff);
        imgOffSound.gameObject.SetActive(_soundManager.isOpenSound);
    }

    private void OnEnable()
    {
        this.WaitNewFrame(() =>
        {
            Signals.Get<LoadLevelHome>().Dispatch(LoadCurrentLevel());
            _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
            _gameModel.isHint = false;
            this.WaitNewFrame(BgColorHome);
            imgOffSound.gameObject.SetActive(_soundManager.isOpenSound);
        });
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
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.GamePlay, () =>
        {
            Signals.Get<LoadLevel>().Dispatch(LoadCurrentLevel());
        });
        
    }
    
    private LevelData LoadCurrentLevel()
    {
        var levelStageMax = StageLevels.Where(s => s.levelStage == 0 || s.isUnLock).Max(s => s.levelStage);
        var levelInStage = StageLevels.Find(s => s.levelStage == levelStageMax).levelData;
        var levelMax = levelInStage.Where(l => l.level == 0 || l.isUnLock).Max(l => l.level);
        var levelData = levelInStage.Find(l => l.level == levelMax);
        _gameModel.levelInState = levelInStage.Count;
        _gameModel.levelPlay = levelMax;
        _gameModel.stagePlay = levelStageMax;
        _gameModel.maxStage = StageLevels.Count;
        Debug.Log($"leve data: {levelData.level} : {levelData.levelStage}");
        return levelData;
    }
    private void LoadStates()
    {
        chooseStates.ShowStage();
    }

    private void SoundOnOff()
    {
        _soundManager.SoundOnOff();
        imgOffSound.gameObject.SetActive(_soundManager.isOpenSound);
    }

    private void Quit()
    {
        Application.Quit();
    }
}