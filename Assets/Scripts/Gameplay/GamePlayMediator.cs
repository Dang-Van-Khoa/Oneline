using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayMediator : MonoBehaviour
{
    [SerializeField] private HintHand hintHand;
    [SerializeField] private Image imgBarLevel, imgBtnBack, imgBtnReload, imgBtnHint, btnImgHome;
    [SerializeField] private Button btnBtnBack, btnBtnReload, btnBtnHint, btnHome;
    [SerializeField] private TextMeshProUGUI txtLevelBar, txtHintFree;
    private const string GameBgColor = "#FFFFFF";
    private Action _back;
    private LevelData _levelData;
    private ScreenManager _screenManager;
    [SerializeField] private Camera _camera;
    private readonly GameModel _gameModel = GameModel.Instance;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnBtnBack.onClick.AddListener(BackClick);
        btnBtnReload.onClick.AddListener(ReloadClick);
        btnBtnHint.onClick.AddListener(HintClick);
        btnHome.onClick.AddListener(HomeClick);
    }

    public void InitGamePlay(LevelData levelData)
    {
        var colorLevel = levelData.colorLevel;
        if(ColorUtility.TryParseHtmlString(GameBgColor, out var newCol))
            if (_camera != null)
                _camera.backgroundColor = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.navBar, out newCol))
            imgBarLevel.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.lineDef, out newCol))
            imgBtnBack.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            imgBtnReload.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            imgBtnHint.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            btnImgHome.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.barText, out newCol))
            txtLevelBar.color = newCol;
        txtLevelBar.SetText($"Level {levelData.level + 1}");
        txtHintFree.SetText(_gameModel.hintFree.ToString());
        
        imgBarLevel.ChangeAlpha(1);
        imgBtnBack.ChangeAlpha(1);
        imgBtnReload.ChangeAlpha(1);
        imgBtnHint.ChangeAlpha(1);
        btnImgHome.ChangeAlpha(1);
        txtLevelBar.ChangeAlpha(1);
    }

    public void Feature(Action back, LevelData levelData)
    {
        _back = back;
        _levelData = levelData;
    }

    private void BackClick()
    {
        if(GameModel.Instance.isHint) return;
        _back.Invoke();
    }

    private void ReloadClick()
    {
        Signals.Get<ReloadSignals>().Dispatch();
    }

    private void HintClick()
    {
        Signals.Get<ReloadSignals>().Dispatch();
        this.WaitNewFrame(() =>
        {
            if(_gameModel.hintFree > 0)
            {
                _gameModel.hintFree--;
                hintHand.ShowHint(_levelData);
            }
            else
            {
                _gameModel.hintFree--;
                hintHand.ShowHint(_levelData);
            }
        });
    }

    private void HomeClick()
    {
        _screenManager.LoadScreen(ScreenManager.Home, () =>
        {
            Signals.Get<LoadLevelHome>().Dispatch(_levelData);
        });
        
    }
}