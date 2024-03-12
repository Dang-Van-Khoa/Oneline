using System;

public interface IRewardAds
{
    bool CanShowAds();
    void LoadAds();
    void ShowAds(Action<bool, string> onRewardedAds);
}