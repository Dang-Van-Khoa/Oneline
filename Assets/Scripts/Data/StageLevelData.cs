using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Asset/StageLevelData", fileName = "StageLevelData")]
public class StageLevelData : ScriptableObject
{
    public List<StageLevel> stageLevels = new List<StageLevel>();

    [ContextMenu("LoadData")]
    private void LoadData()
    {
        stageLevels = new List<StageLevel>();
        var info = new DirectoryInfo($"{Application.dataPath}/Resources/lvls");
        var dirInfo = info.GetDirectories();
        foreach (var d in dirInfo)
        {
            var sta = new StageLevel();
            sta.name = d.Name;
            sta.levelStage = int.Parse(d.Name.Replace("lp", ""));
            stageLevels.Add(sta);
        }

        stageLevels = stageLevels.OrderBy(s => s.levelStage).ToList();

        foreach (var stage in stageLevels)
        {
            var infoFile = new DirectoryInfo($"{Application.dataPath}/Resources/lvls/lp{stage.levelStage}");
            var fileInfos = infoFile.GetFiles();
            foreach (var f in fileInfos)
            {
                if(f.Extension == ".meta") continue;
                var lvl = Resources.Load<TextAsset>($"lvls/lp{stage.levelStage}/{f.Name.Replace(".json", "")}");
                var lv = new Level(int.Parse(f.Name.Replace("lvl", "").Replace(".json", "")), lvl);
                var jObject = JObject.Parse(lvl.text);
                var levelData = new LevelData(jObject);
                levelData.level = lv.level;
                levelData.name = f.Name.Replace(".json", "");
                stage.levelData.Add(levelData);
            }

            stage.levelData = stage.levelData.OrderBy(l => l.level).ToList();
        }
    }
}

[Serializable]
public class StageLevel
{
    public int levelStage;
    public string name;
    //[NonSerialized]
    public bool isUnLock;

    public List<LevelData> levelData = new List<LevelData>();
}