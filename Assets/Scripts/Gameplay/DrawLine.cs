using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class DrawLine : MonoBehaviour
{
    private LineRenderer _lr;
    private static readonly int Color1 = Shader.PropertyToID("_Color");
    private readonly GameModel _gameModel = GameModel.Instance;
    public string edges;
    private Sequence _back;
    private Action<string> _removeEdges;

    public int LineSize => _lr.positionCount;
    public void InitLine(string color, string edges = "")
    {
        _lr = GetComponent<LineRenderer>();
        this.edges = edges;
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

    public Vector2 PositionLineEnd()
    {
        return _lr.GetPosition(LineSize - 1);
    }
    public void RemoveLine(int quantity)
    {
        _back?.Kill();
        _back = DOTween.Sequence().Join(DOVirtual.Vector3(_lr.GetPosition(LineSize - 1), _lr.GetPosition(LineSize - 2),
            0.3f, (v) =>
            {
                if (LineSize >= 2)
                    _lr.SetPosition(LineSize - 1, v);
            })).AppendCallback(() => _lr.positionCount -= quantity);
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
    public void Back()
    {
        _back?.Kill();
        _back = DOTween.Sequence().Join(DOVirtual.Vector3(_lr.GetPosition(LineSize - 1), _lr.GetPosition(LineSize - 2), 0.3f, (v) =>
        {
            _lr.SetPosition(LineSize - 1, v);
        })).AppendCallback(() =>
        {
            SetDataBack();
            Destroy(gameObject);
        });
    }

    private void SetDataBack()
    {
        _gameModel.pointDraws.ForEach(p =>
        {
            var i = p.id == edges.ToCharArray()[0].ToString();
            Debug.Log($"edge: {edges} {p.id}, {i}");
            p.pointContinueDraw = p.id == edges.ToCharArray()[0].ToString();
            p.AnimPintContinueDraw();
        });
    }
}