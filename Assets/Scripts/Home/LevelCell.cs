using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.UI;

public class LevelCell : EnhancedScrollerCellView
{
    [SerializeField] private LevelItem itemLeft, itemRight;
    public void ShowDoubleLevel(DoubleLevel doubleLevel, Action<LevelData> loadLevel)
    {
        itemLeft.ShowLevel(doubleLevel.dataLevelChan, loadLevel);
        itemRight.ShowLevel(doubleLevel.dataLevelLe, loadLevel);
    }
}