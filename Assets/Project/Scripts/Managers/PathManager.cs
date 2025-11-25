using System.Collections.Generic;
using UnityEngine;

public class PathManager : MonoBehaviour
{
    #region Singleton
    private static PathManager _Instance;
    public static PathManager GetInstance()
    {
        if (_Instance == null)
        {
            GameObject lObject = new GameObject(nameof(PathManager));
            lObject.AddComponent<PathManager>();
        }
        return _Instance;
    }
    private void SetInstance()
    {
        if (_Instance == null)
        {
            _Instance = this;
            return;
        }
        else
        {
            Debug.Log($"an instance of {nameof(PathManager)} already exists");
            Destroy(this);
        }
    }
    #endregion
    [SerializeField] public CubePredictor cubePredictorPrefab;
    [SerializeField] public CubeVisual cubeVisualPrefab;
    [SerializeField] public TileUi tileUiPrefab;
    [SerializeField] public Transform cubeContainer;
    [SerializeField] public Transform tileContainer;

    [SerializeField] public RectTransform UiTileContainer; 

    private Dictionary<AnimationType, AnimationCube> _AnimationDico;
    private void Awake()
    {
        SetInstance();
        InitAnimationDico();
    }
    private void InitAnimationDico()
    {
        _AnimationDico = new Dictionary<AnimationType, AnimationCube>();
        foreach (AnimationCube lA in Resources.LoadAll<AnimationCube>("Animation"))
        {
            _AnimationDico.Add(lA.type, lA);
        }
    }
    public AnimationCube GetAnimation(AnimationType pType)
    {
        if (_AnimationDico == null) InitAnimationDico();
        if (_AnimationDico.ContainsKey(pType))
        {
            _AnimationDico[pType].Init();
            return _AnimationDico[pType];
        }
        _AnimationDico[AnimationType.Walk].Init();
        return _AnimationDico[AnimationType.Walk];
    }
    public void ResetCube()
    {
        foreach (Transform child in cubeContainer)
        {
            Destroy(child.gameObject);
        }
    }
    public void ResetTile()
    {
        foreach (Transform child in tileContainer)
        {
            Destroy(child.gameObject);
        }
    }
    public void ResetUi()
    {
        
        foreach (Transform child in UiTileContainer)
        {
            Destroy(child.gameObject);
        }
        Debug.Log("reste");

    }
}
