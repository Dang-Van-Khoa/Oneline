using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    [SerializeField] private GamePlayMediator gamePlayMediator;
    [SerializeField] private Point point;
    [SerializeField] private TextAsset level;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private DrawLine drawLine;

    private void Start()
    {
        LoadData();
    }

    private void LoadData()
    {
        transform.localScale = Vector3.one;
        var jObject = JObject.Parse(level.text);

        var levelData = new LevelData();
        levelData.colorLevel = ColorLevel(jObject);
        levelData.edges = Edges(levelData, jObject);
        levelData.vertices = LoadVertices(levelData, jObject);

        drawLine.SetSizeLine();
        gamePlayMediator.SetColor(levelData.colorLevel);
        SetLineMathPoint(levelData.edges, levelData.vertices);
        ParseData(levelData.vertices, levelData.colorLevel);
    }

    private void SetLineMathPoint(List<Edges> edges, List<Vertices> vertices)
    {
        lineRenderer.positionCount = edges.Count + 1;
        foreach (var e in edges)
        {
            lineRenderer.SetPosition(e.id, vertices.Find(v => v.id == e.start).position);
            lineRenderer.SetPosition(e.id + 1, vertices.Find(v => v.id == e.end).position);
        }
        lineRenderer.Show();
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

    private void ParseData(List<Vertices> vertices, ColorLevel colorLevel)
    {
        foreach (var v in vertices)
        {
            var objPoint = Instantiate(point, transform);
            objPoint.SetPoint(v, colorLevel, Draw);
        }
        
        transform.localScale = Vector3.one * 0.7f;
    }

    private void Draw(PointDraw pointDraw)
    {
        drawLine.Drawing();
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