using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WinLevel : MonoBehaviour
{
    [SerializeField] private Button btnContinue, btnBackHome;
    [SerializeField] private ParticleSystem win;
    private ScreenManager _screenManager;
    private readonly GameModel _gameModel = GameModel.Instance;
    private readonly ShowAdsSignal _showAdsSignal = Signals.Get<ShowAdsSignal>();
    private bool _adsAvailable;
    private SoundManager _soundManager;
    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;

    private void Start()
    {
        _screenManager = ScreenManager.Instance;
        btnContinue.onClick.AddListener(Continue);
        btnBackHome.onClick.AddListener(BackHome);
    }

    private void OnEnable()
    {
        _adsAvailable = AdsManager.Instance.CanShowAds();
        _showAdsSignal.AddListener(ResultShowAds);
        _soundManager = SoundManager.Instance;
        _soundManager.PlayGameSound(Sound.Win);
        ShowWinParticle();
    }

    private void OnDisable()
    {
        _showAdsSignal.RemoveListener(ResultShowAds);
        win.Hide();
    }

    private void ShowWinParticle()
    {
        win.Show();
        win.Play();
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
    private void Continue()
    {
        gameObject.Hide();

        var levelInStage = StageLevels.Find(s => s.levelStage == _gameModel.stagePlay).levelData;
        var levelData = levelInStage.Find(l => l.level == _gameModel.levelPlay);

        if (!levelData.isComplete && _adsAvailable)
        {
            _adsAvailable = false;
            AdsManager.Instance.ShowAds((b, placement) =>
            {
                if (b)
                {
                    Signals.Get<LoadLevel>().Dispatch(levelData);
                }
            });
        }
        else
        {
            Signals.Get<LoadLevel>().Dispatch(levelData);
            Debug.Log("Quang cao khong co san hoac khong phai level xem ads");
        }
    }
    
    private void BackHome()
    {
        gameObject.Hide();
        _screenManager.LoadScreen(ScreenManager.Home, () =>
        {
            Signals.Get<ReloadSignals>().Dispatch();
        });
    }
}