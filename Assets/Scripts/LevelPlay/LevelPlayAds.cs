using System;
using DG.Tweening;
using UnityEngine;

public class LevelPlayAds : MonoBehaviour, BaseAds
{
    [SerializeField] 
    private IronSourceRewardConfig ironSourceConfig = new IronSourceRewardConfig();

    private Action<bool, string> _onRewardedAds;
    private int _currentReloadAds;
    private bool _isOnLoadAds = false;
    public int Priority { get; set; }

    public void Initialize()
    {
        Debug.Log("Ironsource InitEvent");
        if (GameUtils.IsAndroid() || GameUtils.IsIOS())
        {
            _isOnLoadAds = false;
            InitKey();
            InitEvent(); 
        }
    }

    private void InitKey()
    {
        IronSource.Agent.validateIntegration();
        IronSource.Agent.init(ironSourceConfig.ADUnitId);
    }

    private void InitEvent()
    {
        IronSourceEvents.onSdkInitializationCompletedEvent += SdkInitializationCompletedEvent;
        IronSourceRewardedVideoEvents.onAdOpenedEvent += RewardedVideoOnAdOpenedEvent;
        IronSourceRewardedVideoEvents.onAdClosedEvent += RewardedVideoOnAdClosedEvent;
        IronSourceRewardedVideoEvents.onAdAvailableEvent += RewardedVideoOnAdAvailable;
        IronSourceRewardedVideoEvents.onAdUnavailableEvent += RewardedVideoOnAdUnavailable;
        IronSourceRewardedVideoEvents.onAdShowFailedEvent += RewardedVideoOnAdShowFailedEvent;
        IronSourceRewardedVideoEvents.onAdRewardedEvent += RewardedVideoOnAdRewardedEvent;
        IronSourceRewardedVideoEvents.onAdClickedEvent += RewardedVideoOnAdClickedEvent;
        IronSourceRewardedVideoEvents.onAdLoadFailedEvent += RewardVideoOnLoadFailedEvent;

        Debug.Log("Ironsource InitEvent Done");
    }

    #region Ads Event

        private void RewardedVideoOnAdOpenedEvent(IronSourceAdInfo adInfo)
    {
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            Debug.Log("ironsource: ads opened");
        });
    }

    private void RewardedVideoOnAdClosedEvent(IronSourceAdInfo adInfo)
    {
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            Debug.Log("ironsource: ads closed");
        });
    }

    private void RewardedVideoOnAdAvailable(IronSourceAdInfo adInfo)
    {
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            _currentReloadAds = 0;
            _isOnLoadAds = false;
            Signals.Get<LoadAdsSignal>().Dispatch(true);
            Debug.Log("ironsource: ads available");
        });
    }

    private void RewardedVideoOnAdUnavailable()
    {
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            _isOnLoadAds = false;
            ReloadAds();
            Debug.Log($"ironsource: ads unavailable");
        });
    }

    private void RewardedVideoOnAdShowFailedEvent(IronSourceError error, IronSourceAdInfo adInfo)
    {
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            _isOnLoadAds = false;
            ReloadAds();
            Debug.Log($"ironsource: show ads failed: {error.getErrorCode()} - {error.getDescription()}");
        });
    }

    private void RewardedVideoOnAdRewardedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
    {
        Debug.Log("ironsource: rewared video show complete");
        ExecuteOnMainThread.RunOnMainThread.Enqueue(() =>
        {
            Debug.Log("ironsource: rewared video show complete not receive");
            _onRewardedAds?.Invoke(true, placement.getPlacementName());
        });
        Debug.Log("ironsource: rewared video show complete receive");
    }

    private void RewardedVideoOnAdClickedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
    {
        Debug.Log("ironsource: on placement clicked");
    }

    private void RewardVideoOnLoadFailedEvent(IronSourceError error)
    {
        Debug.Log("ironsource: load ads failed");
        ExecuteOnMainThread.RunOnMainThread.Enqueue(ReloadAds);
    }

    private void SdkInitializationCompletedEvent()
    {
        Debug.Log("ironsource: init sdk complete");
    }

    #endregion
    
    public bool CanShowAds()
    {
        return IronSource.Agent.isRewardedVideoAvailable();
    }

    public void LoadAds()
    {
        if (_isOnLoadAds)
        {
            return;
        }
        
        if (!IronSource.Agent.isRewardedVideoAvailable())
        {
            Debug.Log("ironsource: start load ads");
            _isOnLoadAds = true;
            IronSource.Agent.loadRewardedVideo();
        }
    }

    public void ShowAds(Action<bool, string> onRewardedAds)
    {
        _onRewardedAds = onRewardedAds;
        if (CanShowAds())
        {
            Debug.Log("ironsource: start show ads");
            IronSource.Agent.showRewardedVideo();
        }
        else
        {
            Debug.Log("ironsource: show but ads not available");
            if (!_isOnLoadAds && _currentReloadAds < ironSourceConfig.maxCountReload)
            {
                LoadAds();
            }
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        IronSource.Agent.onApplicationPause(pauseStatus);
    }

    private void ReloadAds()
    {
        _currentReloadAds++;
        if (_currentReloadAds < ironSourceConfig.maxCountReload)
        {
            DOVirtual.DelayedCall(ironSourceConfig.timeReloadAds, LoadAds);
        }
        else
        {
            Debug.Log("ironsource: try to retry load ads but ads not available");
            Signals.Get<LoadAdsSignal>().Dispatch(false);
        }
    }
}

[Serializable]
public class IronSourceRewardConfig
{
    [SerializeField] private bool testMode = false;
    [SerializeField] private string androidId = "1cf65367d";
    [SerializeField] private string iosId = "1cf55ee5d";
    [SerializeField] private string androidIdTest = "85460dcd";
    [SerializeField] private string iOSIdTest = "8545d445";
    
    public string ADUnitId
    {
        get
        {
            switch (Application.platform)
            {
                case RuntimePlatform.Android:
                    return testMode ? androidIdTest : androidId;
                case RuntimePlatform.IPhonePlayer:
                    return testMode ? iOSIdTest : iosId;
            }

            return "unexpected_platform";
        }
    }

    public int maxCountReload = 3;
    public float timeReloadAds = 5f;
}