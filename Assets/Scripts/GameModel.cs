using System.Collections.Generic;

public class GameModel : Singleton<GameModel>
{
    public List<PointDraw> pointDraws;

    public int levelPlay, stagePlay, levelInState, currentLevel, maxStage, currentStage;

    public void SetLevelAndState()
    {
        levelPlay++;
        if (levelPlay > levelInState)
        {
            levelPlay = 0;
            if(stagePlay < maxStage)
                stagePlay++;
        }
    }
}