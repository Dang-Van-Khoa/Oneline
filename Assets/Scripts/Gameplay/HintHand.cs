using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class HintHand : MonoBehaviour
{
    private readonly GameModel _gameModel = GameModel.Instance;
    private Sequence _handHint;
    public void ShowHint(LevelData levelData)
    {
        gameObject.Show();
        var posHandMove = new List<Vector2>();
        foreach (var e in levelData.edges)
        {
            if (e.id == 0)
            {
                posHandMove.Add(_gameModel.pointDraws.Find(v => v.id == e.start).PosPoint());
            }
            
            posHandMove.Add(_gameModel.pointDraws.Find(v => v.id == e.end).PosPoint());
        }
        _handHint?.Kill();
        _handHint = DOTween.Sequence();
        for (int i = 0; i < posHandMove.Count; i++)
        {
            var i1 = i;
            _handHint.Join(transform.DOMove(posHandMove[i], 0.5f)).AppendCallback(() =>
            {
                if (i1 == posHandMove.Count - 1)
                {
                    gameObject.Hide();
                }
            });
        }
    }
}