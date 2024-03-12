using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class LevelItem : MonoBehaviour
{
    [SerializeField] private PointLevelCell point;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private Button btnLevel;
    [SerializeField] private Image imgComplete, imgStar, imgLock, imgPlay;
    [SerializeField] private UILineRenderer lineRenderer;
    private List<PointLevelCell> _pointLevelCells; 
    private readonly ShowAdsSignal _showAdsSignal = Signals.Get<ShowAdsSignal>();

    private Action<LevelData> _loadLevel;
    private LevelData _level;
    private bool _isUnLock;
    private Tween _imgPlay;
    private bool _adsAvailable;

    private void Start()
    {
        btnLevel.onClick.AddListener(LoadLevel);
    }
    private void OnEnable()
    {
        _showAdsSignal.AddListener(ResultShowAds);
    }

    private void OnDisable()
    {
        _showAdsSignal.RemoveListener(ResultShowAds);
    }
    public void ShowLevel(LevelData level, Action<LevelData> loadLevel)
    {
        _adsAvailable = AdsManager.Instance.CanShowAds();
        _level = level;
        _level.LoadData();
        _loadLevel = loadLevel;
        txtLevel.SetText($"Level {level.level + 1}");
        imgComplete.gameObject.SetActive(level.isComplete);
        imgStar.gameObject.SetActive(level.isComplete);
        _isUnLock = level.level == 0 || level.isUnLock;
        imgLock.gameObject.SetActive(!_isUnLock);
        imgPlay.gameObject.SetActive(!level.isComplete && _isUnLock);
        if (!level.isComplete && _isUnLock)
        {
            _imgPlay?.Kill();
            _imgPlay = imgPlay.transform.DOScale(1.2f, 0.5f).From(1f).SetLoops(-1, LoopType.Yoyo);
        }

        LoadLevelImage(level.isComplete);
    }

    private void LoadLevelImage(bool isComplete)
    {
        SetLine(isComplete);
        if (_pointLevelCells is { Count: > 0 })
        {
            _pointLevelCells.ForEach(p => Destroy(p.gameObject));
        }
        _pointLevelCells = new List<PointLevelCell>();
        foreach (var v in _level.vertices)
        {
            var objPoint = Instantiate(point, transform);
            objPoint.GetComponent<RectTransform>().anchoredPosition = v.position * 20;
            objPoint.gameObject.SetActive(isComplete);
            objPoint.ShowPoint(v.id, _level.colorLevel.vertex);
            _pointLevelCells.Add(objPoint);
        }
    }

    private void SetLine(bool isComplete)
    {
        lineRenderer.Points = new Vector2[_level.edges.Count + 1];
        foreach (var e in _level.edges)
        {
            lineRenderer.Points[e.id] = _level.vertices.Find(v => v.id == e.start).position * 20;
            lineRenderer.Points[e.id + 1] = _level.vertices.Find(v => v.id == e.end).position * 20;
        }
        lineRenderer.gameObject.SetActive(isComplete);
    }
    
    private void ResultShowAds(bool isSuccess)
    {
        if (isSuccess)
        {
            _adsAvailable = true;
        }
        else
        {
            OnRetryLoadAdsFail();
        }
    }


    private void OnRetryLoadAdsFail()
    {
        _adsAvailable = false;
        if(!gameObject.activeSelf) return;

        Debug.Log("Quảng cáo không khả dụng");
    }

    private void LoadLevel()
    {
        if(!_isUnLock) return;
        GameModel.Instance.levelPlay = _level.level;
        
        if (!_level.isComplete && _adsAvailable)
        {
            _adsAvailable = false;
            AdsManager.Instance.ShowAds((b, placement) =>
            {
                if (b)
                {
                    _loadLevel.Invoke(_level);
                }
            });
        }
        else
        {
            _loadLevel.Invoke(_level);
            Debug.Log("Quang cao khong co san hoac khong phai level xem ads");
        }
    }
}