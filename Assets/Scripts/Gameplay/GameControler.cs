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
    [SerializeField] private TextAsset level;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private DrawLine drawLine;
    private readonly GameModel _gameModel = GameModel.Instance;
    private LevelData _levelData;
    private DrawLine _drawLine, _drawingLine;
    private static readonly int Color1 = Shader.PropertyToID("_Color");

    private void Start()
    {
        LoadData();
    }

    private void LoadData()
    {
        transform.localScale = Vector3.one;
        var jObject = JObject.Parse(level.text);

        _levelData = new LevelData();
        _levelData.colorLevel = ColorLevel(jObject);
        _levelData.edges = Edges(_levelData, jObject);
        _levelData.vertices = LoadVertices(_levelData, jObject);

        SpawnDrawLine();
        gamePlayMediator.SetColor(_levelData.colorLevel);
        SetLineMathPoint(_levelData.edges, _levelData.vertices);
        CreatePoint(_levelData.vertices, _levelData.colorLevel);
    }

    private void SpawnDrawLine()
    {
        _drawLine = Instantiate(drawLine, Vector3.zero, Quaternion.identity);
        _drawLine.SetSizeLine(_levelData.colorLevel.lineAct);
        
        _drawingLine = Instantiate(drawLine, Vector3.zero, Quaternion.identity);
        _drawingLine.SetSizeLine(_levelData.colorLevel.lineAct);
    }

    private void SetLineMathPoint(List<Edges> edges, List<Vertices> vertices)
    {
        var objLineConnect = Instantiate(lineRenderer, transform);
        objLineConnect.positionCount = edges.Count + 1;
        if (ColorUtility.TryParseHtmlString(_levelData.colorLevel.lineDef, out var newColor))
        {
            objLineConnect.sharedMaterial.SetColor(Color1, newColor);
        }
        foreach (var e in edges)
        {
            objLineConnect.SetPosition(e.id, vertices.Find(v => v.id == e.start).position);
            objLineConnect.SetPosition(e.id + 1, vertices.Find(v => v.id == e.end).position);
        }
    }

    private List<Edges> Edges(LevelData levelData, JObject jArray)
    {
        var array = jArray["edges"];
        foreach (var j in array)
        {
            var edges = new Edges(j);
            levelData.edges.Add(edges);
        }
        return levelData.edges;
    }

    private ColorLevel ColorLevel(JObject jObject)
    {
        var j = jObject["color"];
        return new ColorLevel(j);
    }

    private List<Vertices> LoadVertices(LevelData levelData, JObject jArray)
    {
        var ver = jArray["vertices"];
        foreach (var v in ver)
        {
            var vertices = new Vertices(v["id"]!.ToString(),
                new Vector2((float.Parse(v["x"]!.ToString()) / 100f) - 2.7f, (float.Parse(v["y"]!.ToString()) / 100f) - 2.7f));
            levelData.vertices.Add(vertices);
        }

        return levelData.vertices;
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
                break;
            case StateMouse.Drag:
                _drawingLine.SetPosition(_drawingLine.lineSize - 1, pointDraw.PosHand());
                break;
            case StateMouse.Up:
                _drawingLine.RemoveLine(_drawingLine.lineSize);
                if (_drawLine.lineSize <= 0)
                {
                    _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = true);
                }
                break;
            case StateMouse.ConnectPoint:
                if(CheckEdgeToDraw(pointDraw))
                {
                    _drawLine.AddSizeLine(_drawLine.lineSize == 0 ? 2 : 1);
                    if(_drawLine.lineSize == 2)
                        _drawLine.SetPosition(_drawLine.lineSize - 2, pointDraw.PosPoint());
                    var pointConnect = _gameModel.pointDraws.Find(p => p.id == pointDraw.idConnect);
                    _gameModel.pointDraws.ForEach(po => po.pointContinueDraw = false);
                    pointConnect.pointContinueDraw = true;
                    _drawLine.SetPosition(_drawLine.lineSize - 1, pointConnect.PosPoint());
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
            winLevel.Show();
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
}

public class LevelData
{
    public List<Vertices> vertices = new List<Vertices>();
    public List<Edges> edges = new List<Edges>();
    public ColorLevel colorLevel;
}

public class Edges
{
    public bool isConnect;
    public string end;
    public int id;
    public string start;

    public Edges(JToken j)
    {
        end = j["end"]!.ToString();
        id = int.Parse(j["id"]!.ToString());
        start = j["start"]!.ToString();
    }
}

public class ColorLevel
{
    public string barText;
    public string lineConnect;
    public string hintCircle;
    public string lineAct;
    public string btnCircle;
    public string back;
    public string vertex;
    public string hintColor;
    public string navBar;
    public string lineDef;
    public string hintText;

    public ColorLevel(JToken jToken)
    {
        barText = "#" + "#" + jToken["nav_bar_text"];
        lineConnect = "#" + jToken["line_tmp"];
        hintCircle = "#" + jToken["hint_circle"];
        lineAct = "#" + jToken["line_act"];
        btnCircle = "#" + jToken["btn_circle"];
        back = "#" + jToken["back"];
        vertex = "#" + jToken["vertex"];
        hintColor = "#" + jToken["hint_color"];
        navBar = "#" + jToken["nav_bar"];
        lineDef = "#" + jToken["line_def"];
        hintText = "#" + jToken["hint_text"];
    }
}

public class Vertices
{
    public string id;
    public Vector2 position;

    public Vertices(string id, Vector2 position)
    {
        this.id = id;
        this.position = position;
    }
}