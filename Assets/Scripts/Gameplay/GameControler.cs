using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class GameControler : MonoBehaviour
{
    [SerializeField] private GamePlayMediator gamePlayMediator;
    [SerializeField] private Point point;
    [SerializeField] private TextAsset level;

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

        gamePlayMediator.SetColor(levelData.colorLevel);
        ParseData(LoadVertices(levelData, jObject));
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

    private void ParseData(List<Vertices> vertices)
    {
        foreach (var v in vertices)
        {
            var objPoint = Instantiate(point, transform);
            objPoint.SetPoint(v);
        }
        
        transform.localScale = Vector3.one * 0.7f;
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
    public string lintAct;
    public string btnCircle;
    public string back;
    public string vertex;
    public string hintColor;
    public string navBar;
    public string lineDef;
    public string hintText;

    public ColorLevel(JToken jToken)
    {
        barText = jToken["nav_bar_text"].ToString();
        lineConnect = jToken["line_tmp"].ToString();
        hintCircle = jToken["hint_circle"].ToString();
        lintAct = jToken["line_act"].ToString();
        btnCircle = jToken["btn_circle"].ToString();
        back = jToken["back"].ToString();
        vertex = jToken["vertex"].ToString();
        hintColor = jToken["hint_color"].ToString();
        navBar = jToken["nav_bar"].ToString();
        lineDef = jToken["line_def"].ToString();
        hintText = jToken["hint_text"].ToString();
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