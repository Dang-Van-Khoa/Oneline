using System;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Point : MonoBehaviour, PointDraw
{
    [SerializeField] private TextMeshPro txtPoint;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer spriteRenderer, spriteAnim;
    private readonly GameModel _gameModel = GameModel.Instance;

    private Action<PointDraw> _pointDraw;
    private StateMouse _stateMouse;
    private bool _isDrawing;
    private Sequence _point, _hint;
    private SoundManager _soundManager;

    private void Start()
    {
        _soundManager = SoundManager.Instance;
    }

    private void OnMouseDown()
    {
        Debug.Log(pointContinueDraw);
        if(!pointContinueDraw)
        {
            _isDrawing = false;
            return;
        }
        _soundManager.PlayGameSound(Sound.TouchDraw);
        _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
        pointContinueDraw = true;
        AnimPintContinueDraw();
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
        _point.Kill();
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
            spriteAnim.color = newCol;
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
    public void DesTroy()
    {
        Destroy(gameObject);
    }

    public void AnimPintContinueDraw()
    {
        if (pointContinueDraw)
        {
            _point?.Kill();
            _point = DOTween.Sequence().AppendCallback(() => spriteAnim.Show()).Append(transform.DOScale(0.7f, 0.5f).From(0.6f).SetLoops(-1, LoopType.Yoyo)).Join(spriteAnim.transform.DOScale(2f, 0.5f).From(1f)).Join(spriteAnim.DOFade(0, 0.5f).From(1)).AppendCallback(() => spriteAnim.Hide());
        }
        else
        {
            _point?.Kill();
            transform.localScale = Vector3.one * 0.6f;
        }
    }

    public void KillAnimPoint()
    {
        _point?.Kill();
        transform.localScale = Vector3.one * 0.6f;
        spriteAnim.Hide();
    }

    public void KillAnimHint()
    {
        _hint?.Kill();
        spriteAnim.Hide();
    }
    public void AnimHint()
    {
        _hint?.Kill();
        _hint = DOTween.Sequence().AppendCallback(() => spriteAnim.Show()).Append(spriteAnim.transform.DOScale(2f, 0.5f).From(1f).SetLoops(-1, LoopType.Yoyo)).Join(spriteAnim.DOFade(0, 0.5f).From(1).SetLoops(-1, LoopType.Yoyo));
    }
}

public enum StateMouse
{
    Down,
    Drag,
    Up,
    ConnectPoint
}