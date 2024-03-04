using System;
using UnityEngine;

public class DrawLine : MonoBehaviour
{
    private LineRenderer _lr;

    public void SetSizeLine()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.positionCount = 2;
    }

    public void Drawing()
    {
        
    }
}