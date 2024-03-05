using System.Collections.Generic;

public class GameModel : Singleton<GameModel>
{
    public List<PointDraw> pointDraws;

    public int currentLevel, currentStates;
}