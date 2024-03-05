using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class Home : MonoBehaviour
{
    [SerializeField] private GamePlayMediator gamePlayMediator;
    [SerializeField] private ChooseStates chooseStates;
    [SerializeField] private Button btnPlay, btnRate, btnChooseStage, btnSound, btnQuit;
    private readonly GameModel _gameModel = GameModel.Instance;
    private const string HomeBgColor = "#78B6EC";

    private void Start()
    {
        btnChooseStage.onClick.AddListener(LoadStates);
        btnQuit.onClick.AddListener(Quit);
        btnPlay.onClick.AddListener(PlayGame);
        BgColorHome();
        
    }

    private void OnEnable()
    {
        this.WaitNewFrame(() =>
        {
            LoadCurrentLevel(_gameModel.currentLevel, _gameModel.currentStates);
        });
    }

    private void LoadCurrentLevel(int level, int states)
    {
        var lvl = Resources.Load<TextAsset>($"lvls/lp{states}/lvl{level}");
        Signals.Get<LoadLevelHome>().Dispatch(lvl);
    }

    private void BgColorHome()
    {
        if (ColorUtility.TryParseHtmlString(HomeBgColor, out var newColor))
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = newColor;
            }
        }
    }

    private void PlayGame()
    {
        LoadCurrentLevel(_gameModel.currentLevel, _gameModel.currentStates);
        gameObject.Hide();
        gamePlayMediator.Show();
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