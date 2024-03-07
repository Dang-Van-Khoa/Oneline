using System;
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
            LoadCurrentLevel(_gameModel.levelPlay, _gameModel.stagePlay);
            _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
            this.WaitNewFrame(BgColorHome);
        });
    }

    private void LoadCurrentLevel(int level, int stages)
    {
        var lvl = Resources.Load<TextAsset>($"lvls/lp{stages}/lvl{level}");
        var infoFile = new DirectoryInfo($"{Application.dataPath}/Resources/lvls/lp{stages}");
        _gameModel.levelInState = infoFile.GetFiles().Count(i => i.Name.Contains(".json"));
        var infoStage = new DirectoryInfo($"{Application.dataPath}/Resources/lvls");
        _gameModel.maxStage = infoStage.GetDirectories().Length;
        Signals.Get<LoadLevel>().Dispatch(lvl);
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
        LoadCurrentLevel(_gameModel.levelPlay, _gameModel.stagePlay);
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.GamePlay);
        
    }
    private void LoadStates()
    {
        var info = new DirectoryInfo($"{Application.dataPath}/Resources/lvls");
        var dirInfo = info.GetDirectories();
        chooseStates.ShowStage(dirInfo);
    }

    private void Quit()
    {
        Application.Quit();
    }
}