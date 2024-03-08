using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    [SerializeField] private WinLevel winLevel;
    [SerializeField] private GamePlayMediator gamePlayMediator;
    [SerializeField] private Point point;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private DrawLine drawLine;
    private readonly GameModel _gameModel = GameModel.Instance;
    private LevelData _levelData;
    private DrawLine _drawLine, _drawingLine;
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
        this.WaitNewFrame(() => LoadData(_levelData));
    }
    private void LoadData(LevelData level)
    {
        transform.position = Vector3.zero;
        DestroyLineDraw();
        _levelData = level;
        SpawnDrawLine();
        gamePlayMediator.SetColor(_levelData.colorLevel);
        gamePlayMediator.Feature(_drawLine.Back, _levelData);
        SpawnLineAndPoint();
        //this.WaitNewFrame(() => transform.position = Vector3.zero);
    }

    private void LevelHome(LevelData level)
    {
        DestroyLineDraw();
        _levelData = level;
        SpawnDrawLine();
        SpawnLineAndPoint();
        //transform.position = Vector3.up * 1.2f;
        this.WaitNewFrame(() => transform.position = Vector3.up * 1.2f);
    }

    private void SpawnLineAndPoint()
    {
        transform.localScale = Vector3.one;
        RemoveAllEdgeDrawn();
        _drawLine.RemoveEdges(RemoveEdgeDrawn);
        SetLineMathPoint(_levelData.edges, _levelData.vertices);
        CreatePoint(_levelData.vertices, _levelData.colorLevel);
    }

    private void DestroyLineDraw()
    {
        if(_gameModel.pointDraws is { Count: > 0 })
        {
            _gameModel.pointDraws.ForEach(p => p.DesTroy());
            _gameModel.pointDraws.Clear();
        }
        if(_drawingLine != null)
            Destroy(_drawingLine.gameObject);
        if(_drawLine != null)
            Destroy(_drawLine.gameObject);
        if(_lrDef != null)
            Destroy(_lrDef.gameObject);
    }

    private void SpawnDrawLine()
    {
        _drawLine = Instantiate(drawLine, Vector3.zero, Quaternion.identity);
        _drawLine.SetSizeLine(_levelData.colorLevel.lineAct);
        _drawLine.SetWidth(0.18f);
        
        _drawingLine = Instantiate(drawLine, Vector3.zero, Quaternion.identity);
        _drawingLine.SetSizeLine(_levelData.colorLevel.lineAct);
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

    private void CreatePoint(List<Vertices> vertices, ColorLevel colorLevel)
    {
        _gameModel.pointDraws = new List<PointDraw>();
        foreach (var v in vertices)
        {
            var objPoint = Instantiate(point, transform);
            objPoint.SetPoint(v, colorLevel, Draw);
        }
        
        transform.localScale = Vector3.one * 0.7f;
    }

    private void Draw(PointDraw pointDraw)
    {
        switch (pointDraw.StateDraw())
        {
            case StateMouse.Down:
                _drawingLine.SetSize(2);
                _drawingLine.SetPosition(0, pointDraw.PosPoint());
                _drawingLine.SetPosition(1, pointDraw.PosPoint());
                _drawLine.SavePointCross(pointDraw.id);
                break;
            case StateMouse.Drag:
                _drawingLine.SetPosition(_drawingLine.lineSize - 1, pointDraw.PosHand());
                break;
            case StateMouse.Up:
                _drawingLine.RemoveLine(_drawingLine.lineSize);
                if (_drawLine.lineSize <= 0)
                {
                    _gameModel.pointDraws.ForEach(po =>
                    {
                        po.pointContinueDraw = true;
                        po.KillAnimPoint();
                    });
                }
                break;
            case StateMouse.ConnectPoint:
                if(CheckEdgeToDraw(pointDraw))
                {
                    _drawLine.AddSizeLine(_drawLine.lineSize == 0 ? 2 : 1);
                    if(_drawLine.lineSize == 2)
                        _drawLine.SetPosition(_drawLine.lineSize - 2, pointDraw.PosPoint());
                    var pointConnect = _gameModel.pointDraws.Find(p => p.id == pointDraw.idConnect);
                    _gameModel.pointDraws.ForEach(po =>
                    {
                        po.pointContinueDraw = po.id == pointDraw.idConnect;
                        po.AnimPintContinueDraw();
                    });
                    _drawLine.SetPosition(_drawLine.lineSize - 1, pointConnect.PosPoint());
                    _drawLine.SavePointCross(pointDraw.idConnect);
                    _drawingLine.SetPosition(0, pointConnect.PosPoint());
                    
                    CheckWinLevel();
                }
                break;
            default:
                Debug.Log("Not draw");
                break;
        }
    }

    private void CheckWinLevel()
    {
        if(_levelData.edges.Count(e => !e.isConnect) == 0)
        {
            _gameModel.SetLevelAndState();
            winLevel.Show();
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
            Debug.Log($"remove edges {edges}");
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