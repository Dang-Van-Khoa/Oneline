using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class HintHand : MonoBehaviour
{
    private List<PointDraw> _pointDraws;
    private readonly GameModel _gameModel = GameModel.Instance;
    private Sequence _handHint;

    private const int End_Hint = 1;
    private const int Start_Hint = 0;
    public void ShowHint(LevelData levelData)
    {
        _gameModel.isHint = true;
        _pointDraws = new List<PointDraw>();
        foreach (var e in levelData.edges)
        {
            if (e.id == Start_Hint)
            {
                _pointDraws.Add(_gameModel.pointDraws.Find(v => v.id == e.start));
            }
            _pointDraws.Add(_gameModel.pointDraws.Find(v => v.id == e.end));
        }
        _handHint?.Kill();
        _handHint = DOTween.Sequence();
        _gameModel.pointDraws.ForEach(p =>
        {
            p.pointContinueDraw = false;
        });
        _gameModel.pointDraws.Find(p => p == _pointDraws.First()).pointContinueDraw = true;
        HintContinue();
    }

    public void PointConnectContinue()
    {
        _pointDraws.Remove(_pointDraws.First());
        HintContinue();
    }

    private void HintContinue()
    {
        _gameModel.pointDraws.ForEach(p =>
        {
            if (p == _pointDraws.First())
            {
                p.AnimHint();
            }
            else
            {
                p.KillAnimHint();
            }
        });
        Debug.Log(_pointDraws.Count);
        if (_pointDraws.Count == End_Hint)
        {
            _gameModel.isHint = false;
        }
    }
}