using System;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    private LineRenderer _lr;
    private static readonly int Color1 = Shader.PropertyToID("_Color");

    public int lineSize => _lr.positionCount;
    public void SetSizeLine(string color)
    {
        _lr = GetComponent<LineRenderer>();
        _lr.positionCount = 0;
        if (ColorUtility.TryParseHtmlString(color, out var newColor))
        {
            _lr.sharedMaterial.SetColor(Color1, newColor);
        }
    }

    public void RemoveLine(int quantity)
    {
        _lr.positionCount -= quantity;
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

    public void Drawing(Vector3 posDraw)
    {
        
    }
}