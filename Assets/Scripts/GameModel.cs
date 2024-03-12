using System.Collections.Generic;
using UnityEngine;

public class GameModel : Singleton<GameModel>
{
    public List<PointDraw> pointDraws;

    public int levelPlay, stagePlay, levelInState, currentLevel, maxStage, currentStage;

    public int HintFree
    {
        get => !PlayerPrefs.HasKey(LineKey.Hint_Free) ? 0 : PlayerPrefs.GetInt(LineKey.Hint_Free);
        set
        {
            Signals.Get<HintFreeChangeSignals>().Dispatch(value);
            PlayerPrefs.SetInt(LineKey.Hint_Free, value);
        }
    }

    public bool isHint;
    
    private List<StageLevel> StageLevels => GlobalData.Ins.stageLevelData.stageLevels;
    
    public void SetLevelAndState()
    {
        SetDataLevel();
        if (levelPlay > levelInState)
        {
            levelPlay = 0;
            if (stagePlay < maxStage)
                SetDataStage();
        }
    }

    private void SetDataLevel()
    {
        var level = StageLevels.Find(s => s.levelStage == stagePlay).levelData.Find(l => l.level == levelPlay);
        level.isComplete = true;
        levelPlay++;
        if (levelPlay > currentLevel)
        {
            PlayerPrefs.SetInt(LineKey.CURRENT_LEVEL, levelPlay);
        }
        StageLevels.Find(s => s.levelStage == stagePlay).levelData.Find(l => l.level == levelPlay).isUnLock = true;
    }

    private void SetDataStage()
    {
        var stage = StageLevels.Find(s => s.levelStage == stagePlay);
        stagePlay++;
        if (stagePlay > currentStage)
        {
            PlayerPrefs.SetInt(LineKey.CURRENT_STAGE, stagePlay);
        }
        stage.isUnLock = true;

    }
}