using UnityEngine;

public class GlobalData : MonoBehaviour
{
    private static GlobalData _ins;

    public static GlobalData Ins
    {
        get
        {
            if (_ins == null) _ins = FindObjectOfType<GlobalData>();
            return _ins;
        }
    }

    public StageLevelData stageLevelData;
}