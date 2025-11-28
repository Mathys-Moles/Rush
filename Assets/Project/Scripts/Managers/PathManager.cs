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

    [SerializeField] public GameObject loseScreen;
    [SerializeField] public GameObject winScreen;

    [SerializeField] private Dictionary<AnimationType, AnimationCube> _AnimationDico;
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

        if (_AnimationDico.ContainsKey(pType)) return _AnimationDico[pType].Init();
        return _AnimationDico[AnimationType.Walk].Init();
    }
    public void ClearChild(Transform pParent)
    {
        foreach (Transform lChild in pParent) Destroy(lChild.gameObject);
    }
    public void ClearChild(params Transform[] pParents)
    {
        foreach (Transform lParent in pParents)
            foreach (Transform lChild in lParent) Destroy(lChild.gameObject);
    }
}
