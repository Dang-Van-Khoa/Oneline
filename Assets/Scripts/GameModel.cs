using System.Collections.Generic;

public class GameModel : Singleton<GameModel>
{
    public List<PointDraw> pointDraws;

    public int levelPlay, stagePlay, levelInState, currentLevel, maxStage, currentStage;
    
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
        StageLevels.Find(s => s.levelStage == stagePlay).levelData.Find(l => l.level == levelPlay).isUnLock = true;
    }

    private void SetDataStage()
    {
        var stage = StageLevels.Find(s => s.levelStage == stagePlay);
        stagePlay++;
        stage.isUnLock = true;

    }
}