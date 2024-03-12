using UnityEngine;

public class ReloadSignals : ASignal{}
public class LoadLevel : ASignal<LevelData>{}
public class LoadLevelHome : ASignal<LevelData>{}
public class LoadAdsSignal : ASignal<bool> { }
public class ShowAdsSignal : ASignal<bool> { }
public class HintFreeChangeSignals : ASignal<int>{}