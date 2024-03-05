using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Point : MonoBehaviour, PointDraw
{
    [SerializeField] private TextMeshPro txtPoint;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private readonly GameModel _gameModel = GameModel.Instance;
    private readonly ReloadSignals _reloadSignals = Signals.Get<ReloadSignals>();

    private Action<PointDraw> _pointDraw;
    private StateMouse _stateMouse;
    private bool _isDrawing;

    private void OnEnable()
    {
        _reloadSignals.AddListener(ReloadLevel);
    }

    private void OnDisable()
    {
        _reloadSignals.RemoveListener(ReloadLevel);
    }

    private void ReloadLevel()
    {
        Destroy(gameObject);
    }
    private void OnMouseDown()
    {
        Debug.Log(pointContinueDraw);
        if(!pointContinueDraw)
        {
            _isDrawing = false;
            return;
        }
        _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
        pointContinueDraw = true;
        _isDrawing = true;
        _stateMouse = (StateMouse.Down);
        _pointDraw.Invoke(this);
    }

    private void OnMouseDrag()
    {
        if(!_isDrawing) return;
        _stateMouse = (StateMouse.Drag);
        _pointDraw.Invoke(this);

        foreach (var p in _gameModel.pointDraws.Where(p => Vector3.Distance(PosHand(), p.PosPoint()) < 0.5f))
        {
            idConnect = p.id;
            _stateMouse = (StateMouse.ConnectPoint);
            _pointDraw.Invoke(this);
        }
    }

    private void OnMouseUp()
    {
        if(!_isDrawing) return;
        _stateMouse = (StateMouse.Up);
        _pointDraw.Invoke(this);
    }

    public void SetPoint(Vertices vertices, ColorLevel colorLevel, Action<PointDraw> pointDraw)
    {
        _gameModel.pointDraws.Add(this);
        pointContinueDraw = true;
        id = vertices.id;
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

    public StateMouse StateDraw()
    {
        return _stateMouse;
    }

    public string id { get; set; }
    public string idConnect { get; set; }
    public bool isConnect { get; set; }
    public bool pointContinueDraw { get; set; }
}

public enum StateMouse
{
    Down,
    Drag,
    Up,
    ConnectPoint
}