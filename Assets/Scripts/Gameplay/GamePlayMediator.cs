using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayMediator : MonoBehaviour
{
    [SerializeField] private Image imgBarLevel, imgBtnBack, imgBtnReload, imgBtnHint, btnImgHome;
    [SerializeField] private Button btnBtnBack, btnBtnReload, btnBtnHint, btnHome;
    [SerializeField] private TextMeshProUGUI txtLevelBar;
    private const string GameBgColor = "FFFFFF";
    
    private void Start()
    {
        btnBtnBack.onClick.AddListener(BackClick);
        btnBtnReload.onClick.AddListener(ReloadClick);
        btnBtnHint.onClick.AddListener(HintClick);
        btnHome.onClick.AddListener(HomeClick);
    }

    public void SetColor(ColorLevel colorLevel)
    {
        if(ColorUtility.TryParseHtmlString(GameBgColor, out var newCol))
            if (Camera.main != null)
                Camera.main.backgroundColor = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.navBar, out newCol))
            imgBarLevel.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.lineDef, out newCol))
            imgBtnBack.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            imgBtnReload.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            imgBtnHint.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.btnCircle, out newCol))
            btnImgHome.color = newCol;
        if(ColorUtility.TryParseHtmlString(colorLevel.barText, out newCol))
            txtLevelBar.color = newCol;
        
        imgBarLevel.ChangeAlpha(1);
        imgBtnBack.ChangeAlpha(1);
        imgBtnReload.ChangeAlpha(1);
        imgBtnHint.ChangeAlpha(1);
        btnImgHome.ChangeAlpha(1);
        txtLevelBar.ChangeAlpha(1);
    }

    private void BackClick()
    {
        
    }

    private void ReloadClick()
    {
        
    }

    private void HintClick()
    {
        
    }

    private void HomeClick()
    {
        
    }
}