using System.Collections.Generic;
using System.IO;
using System.Linq;
using EnhancedUI.EnhancedScroller;
using UnityEngine;

public class ChooseLevel : MonoBehaviour, IEnhancedScrollerDelegate
{
    [SerializeField] private EnhancedScroller scroll;
    [SerializeField] private EnhancedScrollerCellView cellView;
    private List<Level> _levels;

    public void ShowLevel(FileInfo[] fileInfos, int stage)
    {
        gameObject.Show();
        _levels = new List<Level>();
        foreach (var f in fileInfos)
        {
            var lvl = Resources.Load<TextAsset>($"lvls/lp{stage}/{f.Name}");
            var lv = new Level(int.Parse(f.Name.Replace("lv", "")), lvl);
            _levels.Add(lv);
            _levels = _levels.OrderBy(l => l.level).ToList();
        }
    }
    public int GetNumberOfCells(EnhancedScroller scroller)
    {
        return _levels.Count;
    }

    public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
    {
        throw new System.NotImplementedException();
    }

    public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
    {
        throw new System.NotImplementedException();
    }
}

public class Level
{
    public int level;
    public TextAsset txtLevel;

    public Level(int level, TextAsset txtLevel)
    {
        this.level = level;
        this.txtLevel = txtLevel;
    }
}