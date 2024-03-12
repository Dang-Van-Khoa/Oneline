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
    private readonly ShowAdsSignal _showAdsSignal = Signals.Get<ShowAdsSignal>();
    private readonly HintFreeChangeSignals _hintFreeChangeSignals = Signals.Get<HintFreeChangeSignals>();
    private bool _adsAvailable;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnBtnBack.onClick.AddListener(BackClick);
        btnBtnReload.onClick.AddListener(ReloadClick);
        btnBtnHint.onClick.AddListener(HintClick);
        btnHome.onClick.AddListener(HomeClick);
    }
    
    private void OnEnable()
    {
        _showAdsSignal.AddListener(ResultShowAds);
        _hintFreeChangeSignals.AddListener(SetHintValue);
    }

    private void OnDisable()
    {
        _showAdsSignal.RemoveListener(ResultShowAds);
        _hintFreeChangeSignals.RemoveListener(SetHintValue);
    }

    public void InitGamePlay(LevelData levelData)
    {
        _adsAvailable = AdsManager.Instance.CanShowAds();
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
        txtHintFree.SetText(_gameModel.HintFree.ToString());
        
        imgBarLevel.ChangeAlpha(1);
        imgBtnBack.ChangeAlpha(1);
        imgBtnReload.ChangeAlpha(1);
        imgBtnHint.ChangeAlpha(1);
        btnImgHome.ChangeAlpha(1);
        txtLevelBar.ChangeAlpha(1);
    }

    private void SetHintValue(int value)
    {
        txtHintFree.SetText(value.ToString());
    }
    private void ResultShowAds(bool isSuccess)
    {
        if (isSuccess)
        {
            _adsAvailable = true;
        }
        else
        {
            OnRetryLoadAdsFail();
        }
    }


    private void OnRetryLoadAdsFail()
    {
        _adsAvailable = false;
        if(!gameObject.activeSelf) return;

        Debug.Log("Quảng cáo không khả dụng");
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
        if(_gameModel.isHint) return;
        Signals.Get<ReloadSignals>().Dispatch();
        this.WaitNewFrame(() =>
        {
            if(_gameModel.HintFree > 0)
            {
                _gameModel.HintFree--;
                ShowHint();
            }
            else
            {
                if (_adsAvailable)
                {
                    _adsAvailable = false;
                    AdsManager.Instance.ShowAds((b, placement) =>
                    {
                        if (b)
                        {
                            ShowHint();
                        }
                    });
                }
                else
                {
                    Debug.Log("Quang cao khong co san");
                }
                
            }
        });
    }

    private void ShowHint()
    {
        hintHand.ShowHint(_levelData);
    }

    private void HomeClick()
    {
        _screenManager.LoadScreen(ScreenManager.Home, () =>
        {
            Signals.Get<LoadLevelHome>().Dispatch(_levelData);
        });
        
    }
}