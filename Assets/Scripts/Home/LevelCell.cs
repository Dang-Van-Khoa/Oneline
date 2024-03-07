using System;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

public class LevelCell : EnhancedScrollerCellView
{
    [SerializeField] private LevelItem itemLeft, itemRight;
    public void ShowDoubleLevel(DoubleLevel doubleLevel, Action<TextAsset> loadLevel)
    {
        itemLeft.ShowLevel(new Level(doubleLevel.levelChan, doubleLevel.txtLevelChan), loadLevel);
        itemRight.ShowLevel(new Level(doubleLevel.levelLe, doubleLevel.txtLevelLe), loadLevel);
    }
}