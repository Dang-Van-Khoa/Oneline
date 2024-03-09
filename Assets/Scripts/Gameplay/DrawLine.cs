using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    private LineRenderer _lr;
    private static readonly int Color1 = Shader.PropertyToID("_Color");
    private readonly GameModel _gameModel = GameModel.Instance;
    private List<string> _points;
    private Sequence _back;
    private Action<string> _removeEdges;

    public int lineSize => _lr.positionCount;
    public void SetSizeLine(string color)
    {
        _lr = GetComponent<LineRenderer>();
        _points = new List<string>();
        _lr.positionCount = 0;
        if (ColorUtility.TryParseHtmlString(color, out var newColor))
        {
            _lr.sharedMaterial.SetColor(Color1, newColor);
        }
    }

    private void OnDisable()
    {
        _back?.Kill();
    }

    public void SavePointCross(string point)
    {
        _points.Add(point);
    }

    public void RemoveLine(int quantity)
    {
        _back?.Kill();
        _back = DOTween.Sequence().Join(DOVirtual.Vector3(_lr.GetPosition(lineSize - 1), _lr.GetPosition(lineSize - 2),
            0.3f, (v) =>
            {
                if (lineSize >= 2)
                    _lr.SetPosition(lineSize - 1, v);
            })).AppendCallback(() => _lr.positionCount -= quantity);
    }
    public void AddSizeLine(int quantity)
    {
        _lr.positionCount += quantity;
    }

    public void SetSize(int quantity)
    {
        _lr.positionCount = quantity;
    }
    public void SetPosition(int index, Vector3 pos)
    {
        _lr.SetPosition(index, pos);
    }

    public void SetWidth(float width)
    {
        _lr.widthMultiplier = width;
    }

    public void RemoveEdges(Action<string> edges)
    {
        _removeEdges = edges;
    }
    public void Back()
    {
        if(lineSize < 2) return;
        _back?.Kill();
        _back = DOTween.Sequence().Join(DOVirtual.Vector3(_lr.GetPosition(lineSize - 1), _lr.GetPosition(lineSize - 2), 0.3f, (v) =>
        {
            if(lineSize >= 2)
                _lr.SetPosition(lineSize - 1, v);
        })).AppendCallback(SetDataBack);
    }

    private void SetDataBack()
    {
        var edges = _points[^1] + _points[^2];
        for (int i = 0; i < 3; i++)
            _removeEdges?.Invoke(edges);
        var last = _points.Last();
        _points.RemoveAt(_points.Count - 1);
        for (int i = 0; i < 3; i++)
        {
            if (last == _points.Last())
            {
                _points.Remove(last);
            }
            else
            {
                break;
            }
        }
        
        Debug.Log(_points.Last());
        _gameModel.pointDraws.ForEach(p =>
        {
            p.pointContinueDraw = p.id == _points.Last();
            p.AnimPintContinueDraw();
        });
        _lr.positionCount--;
        if (lineSize == 1)
        {
            _points.RemoveAt(0);
            _lr.positionCount--;
            _gameModel.pointDraws.ForEach(p =>
            {
                p.pointContinueDraw = true;
                p.KillAnimPoint();
            });
        }
    }
}