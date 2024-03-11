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
    private readonly GameModel _gameModel = GameModel.Instance;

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
            sta.isUnLock = sta.levelStage <= _gameModel.currentStage;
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
                var names = f.Name.Replace(".json", "");
                var level = int.Parse(names.Replace("lvl", ""));
                var levelData = new LevelData(level, stage.levelStage);
                levelData.isUnLock = levelData.level <= _gameModel.currentLevel;
                levelData.isComplete = levelData.level < _gameModel.currentLevel;
                stage.levelData.Add(levelData);
            }

            stage.levelData = stage.levelData.OrderBy(l => l.level).ToList();
        }
    }

    public void LoadLevel()
    {
        GetCurrentLevelAndStage();
        
        foreach (var stage in stageLevels)
        {
            foreach (var l in stage.levelData)
            {
                l.isUnLock = l.level <= _gameModel.currentLevel;
                l.isComplete = l.level < _gameModel.currentLevel;
            }
        }
    }

    private void GetCurrentLevelAndStage()
    {
        if (PlayerPrefs.HasKey(LineKey.CURRENT_LEVEL))
        {
            _gameModel.currentLevel = PlayerPrefs.GetInt(LineKey.CURRENT_LEVEL);
        }
        else
        {
            PlayerPrefs.SetInt(LineKey.CURRENT_LEVEL, _gameModel.levelPlay);
        }
        
        if (PlayerPrefs.HasKey(LineKey.CURRENT_STAGE))
        {
            _gameModel.currentStage = PlayerPrefs.GetInt(LineKey.CURRENT_STAGE);
        }
        else
        {
            PlayerPrefs.SetInt(LineKey.CURRENT_STAGE, _gameModel.stagePlay);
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