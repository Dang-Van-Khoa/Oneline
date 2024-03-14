using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    [SerializeField] private WinLevel winLevel;
    [SerializeField] private GamePlayMediator gamePlayMediator;
    [SerializeField] private Point point;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private DrawLine drawLine, drawingLine;
    [SerializeField] private HintHand hintHand;
    private readonly GameModel _gameModel = GameModel.Instance;
    private LevelData _levelData;
    private DrawLine _drawingLine;
    private List<DrawLine> _drawLines;
    private LineRenderer _lrDef;
    private static readonly int Color1 = Shader.PropertyToID("_Color");

    private readonly ReloadSignals _reloadSignals = Signals.Get<ReloadSignals>();
    private readonly LoadLevel _loadLevel = Signals.Get<LoadLevel>();
    private readonly LoadLevelHome _loadLevelHome = Signals.Get<LoadLevelHome>();
    

    private void OnEnable()
    {
        _reloadSignals.AddListener(ReloadLevel);
        _loadLevelHome.AddListener(LevelHome);
        _loadLevel.AddListener(LoadData);
    }

    private void OnDisable()
    {
        _reloadSignals.RemoveListener(ReloadLevel);
        _loadLevelHome.RemoveListener(LevelHome);
        _loadLevel.RemoveListener(LoadData);
    }

    private void ReloadLevel()
    {
        this.WaitNewFrame(() =>
        {
            LoadData(_levelData);
            if (_gameModel.isHint)
            {
                hintHand.ShowHint(_levelData);
            }
        });
    }
    private void LoadData(LevelData level)
    {
        transform.position = Vector3.zero;
        DestroyLineDraw();
        _levelData = level;
        _levelData.LoadData();
        _drawLines = new List<DrawLine>();
        SpawnDrawLine();
        gamePlayMediator.InitGamePlay(_levelData);
        gamePlayMediator.Feature(BackLine, _levelData);
        SpawnLineAndPoint(0.7f);
        //this.WaitNewFrame(() => transform.position = Vector3.zero);
    }

    private void LevelHome(LevelData level)
    {
        DestroyLineDraw();
        _levelData = level;
        _levelData.LoadData();
        SpawnDrawLine();
        SpawnLineAndPoint(0.55f);
        //transform.position = Vector3.up * 1.2f;
        this.WaitNewFrame(() => transform.position = Vector3.up * 1.2f);
    }

    private void SpawnLineAndPoint(float scale)
    {
        transform.localScale = Vector3.one;
        RemoveAllEdgeDrawn();
        SetLineMathPoint(_levelData.edges, _levelData.vertices);
        CreatePoint(_levelData.vertices, _levelData.colorLevel, scale);
    }

    private void BackLine()
    {
        if (_drawLines is not { Count: > 0 }) return;
        RemoveEdgeDrawn(_drawLines.Last().edges);
        _drawLines.Last().Back();
        _drawLines.Remove(_drawLines.Last());
        Debug.Log($"BackLine: {_drawLines.Count}");
        if (_drawLines.Count <= 0)
        {
            this.WaitTimeout(() =>
            {
                _gameModel.pointDraws.ForEach(p =>
                {
                    p.pointContinueDraw = true;
                    p.KillAnimPoint();
                });
            }, 0.35f);
        }
    }

    private void DestroyLineDraw()
    {
        if(_gameModel.pointDraws is { Count: > 0 })
        {
            _gameModel.pointDraws.ForEach(p => p.DesTroy());
            _gameModel.pointDraws.Clear();
        }

        if (_drawLines is { Count: > 0 })
        {
            _drawLines.ForEach(d => Destroy(d.gameObject));
            _drawLines.Clear();
        }
        if(_drawingLine != null)
            Destroy(_drawingLine.gameObject);
        if(_lrDef != null)
            Destroy(_lrDef.gameObject);
    }

    private void SpawnDrawLine()
    {
        _drawingLine = Instantiate(drawingLine, Vector3.zero, Quaternion.identity);
        _drawingLine.InitLine("#BC86B8");
        _drawingLine.SetWidth(0.18f);
    }

    private void SetLineMathPoint(List<Edges> edges, List<Vertices> vertices)
    {
        _lrDef = Instantiate(lineRenderer, transform);
        _lrDef.positionCount = edges.Count + 1;
        if (ColorUtility.TryParseHtmlString(_levelData.colorLevel.lineDef, out var newColor))
        {
            _lrDef.sharedMaterial.SetColor(Color1, newColor);
        }
        foreach (var e in edges)
        {
            _lrDef.SetPosition(e.id, vertices.Find(v => v.id == e.start).position);
            _lrDef.SetPosition(e.id + 1, vertices.Find(v => v.id == e.end).position);
        }
    }

    private void CreatePoint(List<Vertices> vertices, ColorLevel colorLevel, float scale)
    {
        _gameModel.pointDraws = new List<PointDraw>();
        foreach (var v in vertices)
        {
            var objPoint = Instantiate(point, transform);
            objPoint.SetPoint(v, colorLevel, Draw);
        }
        
        transform.localScale = Vector3.one * scale;
    }

    private void Draw(PointDraw pointDraw)
    {
        switch (pointDraw.StateDraw())
        {
            case StateMouse.Down:
                _drawingLine.SetSize(2);
                _drawingLine.SetPosition(0, pointDraw.PosPoint());
                _drawingLine.SetPosition(1, pointDraw.PosPoint());
                if(_levelData.edges.Count(e => e.isConnect) <= 0)
                    CheckHint();
                break;
            case StateMouse.Drag:
                _drawingLine.SetPosition(_drawingLine.LineSize - 1, pointDraw.PosHand());
                break;
            case StateMouse.Up:
                _drawingLine.RemoveLine(_drawingLine.LineSize);
                if (_drawLines.Count <= 0)
                {
                    if (_gameModel.isHint)
                    {
                        hintHand.ShowHint(_levelData);
                    }
                    else
                    {
                        _gameModel.pointDraws.ForEach(po =>
                        {
                            po.pointContinueDraw = true;
                            po.KillAnimPoint();
                        });
                    }
                }
                break;
            case StateMouse.ConnectPoint:
                if(CheckEdgeToDraw(pointDraw))
                {
                    var pointConnect = _gameModel.pointDraws.Find(p => p.id == pointDraw.idConnect);
                    var edge = _drawLines.Count == 0
                        ? pointDraw.id + pointConnect.id
                        : _drawLines.Last().edges.ToCharArray()[1] + pointConnect.id;
                    SpawnLineCompleteEdge(pointDraw.PosPoint(), pointConnect.PosPoint(), edge);
                    _gameModel.pointDraws.ForEach(po =>
                    {
                        po.pointContinueDraw = po.id == pointDraw.idConnect;
                        po.KillAnimPoint();
                        po.AnimPintContinueDraw();
                    });
                    _drawingLine.SetPosition(0, pointConnect.PosPoint());

                    Debug.Log(_levelData.edges.Count(e => !e.isConnect));
                    if(_levelData.edges.Count(e => !e.isConnect) > 0)
                        CheckHint();
                    CheckWinLevel();
                }
                break;
            default:
                Debug.Log("Not draw");
                break;
        }
    }

    private void SpawnLineCompleteEdge(Vector2 posStart, Vector2 posEnd, string edges)
    {
        var line = Instantiate(drawLine, Vector3.zero, Quaternion.identity);
        line.InitLine(_levelData.colorLevel.lineAct, edges);
        line.SetWidth(0.18f);
        
        line.SetSize(2);
        var positionStart = _drawLines.Count == 0 ? posStart : _drawLines.Last().PositionLineEnd();
        line.SetPosition(0, positionStart);
        line.SetPosition(1, posEnd);

        _drawLines.Add(line);
    }

    private void CheckHint()
    {
        if (_gameModel.isHint)
        {
            hintHand.PointConnectContinue();
        }
    }
    private void CheckWinLevel()
    {
        if(_levelData.edges.Count(e => !e.isConnect) == 0)
        {
            _gameModel.SetLevelAndState();
            _drawingLine.Hide();
            this.WaitTimeout(() =>
            {
                winLevel.Show();
            }, 0.5f);
        }
    }

    private bool CheckEdgeToDraw(PointDraw pointDraw)
    {
        var edges = _gameModel.pointDraws.Find(p => p.pointContinueDraw).id + pointDraw.idConnect;
        foreach (var e in _levelData.edges.Where(e => !e.isConnect && edges.Contains(e.start) && edges.Contains(e.end)))
        {
            e.isConnect = true;
            return true;
        }
        return false;
    }

    private void RemoveEdgeDrawn(string edges)
    {
        foreach (var e in _levelData.edges.Where(e => edges.Contains(e.start) && edges.Contains(e.end)))
        {
            e.isConnect = false;
        }
    }

    private void RemoveAllEdgeDrawn()
    {
        foreach (var e in _levelData.edges)
        {
            e.isConnect = false;
        }
    }
}