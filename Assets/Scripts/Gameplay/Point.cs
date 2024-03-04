using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Point : MonoBehaviour, PointDraw
{
    [SerializeField] private TextMeshPro txtPoint;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Action<PointDraw> _pointDraw;

    private void OnMouseDown()
    {
        _pointDraw?.Invoke(this);
    }

    private void OnMouseUp()
    {
        _pointDraw?.Invoke(this);
    }

    public void SetPoint(Vertices vertices, ColorLevel colorLevel, Action<PointDraw> pointDraw)
    {
        _pointDraw = pointDraw;
        gameObject.Show();
        meshRenderer.sortingLayerName = "Point";
        meshRenderer.sortingOrder = 10;
        transform.position = vertices.position;
        txtPoint.text = (vertices.id);
        
        if (ColorUtility.TryParseHtmlString(colorLevel.vertex, out var newCol))
        {
            spriteRenderer.color = newCol;
        }
    }

    [ContextMenu("pos")]
    private void Position()
    {
        Debug.Log(transform.position);
    }

    public Vector2 PosPoint()
    {
        return transform.position;
    }

    public Vector2 PosHand()
    {
        return Camera.main!.ScreenToWorldPoint(Input.mousePosition);
    }
}