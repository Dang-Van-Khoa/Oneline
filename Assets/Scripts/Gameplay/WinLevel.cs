using System;
using UnityEngine;
using UnityEngine.UI;

public class WinLevel : MonoBehaviour
{
    [SerializeField] private Button btnContinue, btnBackHome;
    private ScreenManager _screenManager;
    private readonly GameModel _gameModel = GameModel.Instance;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnContinue.onClick.AddListener(Continue);
        btnBackHome.onClick.AddListener(BackHome);
    }

    private void Continue()
    {
        gameObject.Hide();
        var lvl = Resources.Load<TextAsset>($"lvls/lp{_gameModel.stagePlay}/lvl{_gameModel.levelPlay}");
        Debug.Log($"lvls/lp{_gameModel.stagePlay}/lvl{_gameModel.levelPlay}");
        Signals.Get<LoadLevel>().Dispatch(lvl);
    }
    private void BackHome()
    {
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.Home);
        Signals.Get<ReloadSignals>().Dispatch();
    }
}