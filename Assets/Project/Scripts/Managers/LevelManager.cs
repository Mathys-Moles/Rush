using System;
using System.Linq;
using UnityEditor;
using UnityEngine;



public class LevelManager : MonoBehaviour, ISelectable
{

    [SerializeField] private Spawner[] _Spawner;
    [SerializeField] public TileData[] levelResources;
    [SerializeField] private int _TotalCube;


    private int _CubeCount;

    [OnEditButton]
    private void LoadLv()
    {
        _TotalCube = 0;
        _Spawner = GetComponentsInChildren<Spawner>();
        foreach (Spawner lPawner in _Spawner)
        {
            _TotalCube += lPawner.NSpawn;
        }
    }
    public void Select()
    {
        CubeVisual.OnFinish += CubeFinishCounter;
        GameManager.OnReset += OnReset;
        GameManager.OnExit += UnSelect;
        foreach (Spawner lS in _Spawner) lS.Select();
        foreach (TileData lResours in levelResources) TileUi.Create(lResours);
    }

    public void UnSelect()
    {
        CubeVisual.OnFinish -= CubeFinishCounter;
        GameManager.OnReset -= OnReset;
        GameManager.OnExit -= UnSelect;
        OnReset();
        foreach (Spawner lS in _Spawner) lS.UnSelect();
        _CubeCount = 0;

        PathManager lPath = PathManager.GetInstance();
        lPath.ClearChild(lPath.cubeContainer, lPath.UiTileContainer, lPath.tileContainer);
    }
    public void OnReset()
    {
        
        foreach (Spawner lS in _Spawner) lS.Reset();
        _CubeCount = 0;
    }
  
    public void OnHover()
    {
    }

    public void UnHover()
    {
    }

    private void CubeFinishCounter(bool pWin,Vector3 pPos)
    {
        if (!pWin)
        {
            Lose();
            return;
        }
        _CubeCount++;
        if (_CubeCount >= _TotalCube) Win();
    }
    private void Win() => PathManager.GetInstance().winScreen.SetActive(true);
    private void Lose() => PathManager.GetInstance().loseScreen.SetActive(true);
}
