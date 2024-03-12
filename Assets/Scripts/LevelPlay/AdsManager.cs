using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AdsManager : MonoSingleton<AdsManager>, IRewardAds, IInitializeAds
{

    private List<BaseAds> _listAds = new List<BaseAds>();


    protected override void Start()
    {
        base.Start();
        _listAds = GetComponentsInChildren<BaseAds>().ToList();
        Initialize();
    }
    
    private void OnEnable()
    {
        Signals.Get<LoadAdsSignal>().AddListener(ResultLoadAds);
    }

    private void OnDisable()
    {
        Signals.Get<LoadAdsSignal>().RemoveListener(ResultLoadAds);
    }

    private void ResultLoadAds(bool loadSuccess)
    {
        if (loadSuccess)
        {
            Signals.Get<ShowAdsSignal>().Dispatch(true);
        }
        else
        {
            if (!CanShowAds())
            {
                Debug.Log("All ads not available");
                Signals.Get<ShowAdsSignal>().Dispatch(false);
            }
            else
            {
                Signals.Get<ShowAdsSignal>().Dispatch(true);
            }
        }
    }

    public bool CanShowAds()
    {
        return _listAds.Any(s => s.CanShowAds());
    }

    public void LoadAds()
    {
        _listAds.ForEach(s => s.LoadAds());
    }

    public void ShowAds(Action<bool, string> onRewardedAds)
    {
        foreach (var ad in _listAds)
        {
            if (ad.CanShowAds())
            {
                ad.ShowAds(onRewardedAds);
                return;
            }
        }
        
        LoadAndShowAds();
    }

    private void LoadAndShowAds()
    {
        if (!CanShowAds())
        {
            LoadAds();
        }
    }

    public int Priority { get; set; }
    public void Initialize()
    {
        _listAds.ForEach(s => s.Initialize());
    }
}