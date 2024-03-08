using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PointLevelCell : MonoBehaviour
{
    [SerializeField] private Image imtPoint;
    [SerializeField] private TextMeshProUGUI txtPont;

    public void ShowPoint(string namePoint, string colorLevel)
    {
        txtPont.SetText(namePoint);

        if (ColorUtility.TryParseHtmlString(colorLevel, out var newCol))
        {
            imtPoint.color = newCol;
        }
    }
}