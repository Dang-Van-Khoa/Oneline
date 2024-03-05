using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class LevelData
{
    public List<Vertices> vertices;
    public List<Edges> edges;
    public ColorLevel colorLevel;

    public LevelData(JObject jObject)
    {
        ColorLevel(jObject);
        Edges(jObject);
        LoadVertices(jObject);
    }
    
    private List<Edges> Edges(JObject jObject)
    {
        edges = new List<Edges>();
        var array = jObject["edges"];
        foreach (var j in array)
        {
            var item = new Edges(j);
            edges.Add(item);
        }
        return edges;
    }

    private ColorLevel ColorLevel(JObject jObject)
    {
        var j = jObject["color"];
        colorLevel = new ColorLevel(j);
        return colorLevel;
    }

    private List<Vertices> LoadVertices(JObject jArray)
    {
        vertices = new List<Vertices>();
        var ver = jArray["vertices"];
        foreach (var v in ver)
        {
            var verts = new Vertices(v["id"]!.ToString(),
                new Vector2((float.Parse(v["x"]!.ToString()) / 100f) - 2.7f, (float.Parse(v["y"]!.ToString()) / 100f) - 2.7f));
            vertices.Add(verts);
        }

        return vertices;
    }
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