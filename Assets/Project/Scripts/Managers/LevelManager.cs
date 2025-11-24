using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
public enum TypeOfTile { Arrow, Conveyor, Stopper, Teleporter, TurnStile }
[Serializable]
public struct LevelResource
{
    public TypeOfTile type;
    public float angle;
    public int count;
}

public class LevelManager : MonoBehaviour, ISelectable
{

    private Spawner[] _Spawner;
    [SerializeField] public LevelResource[] levelResources;
    private int _TotalCube;
    private int _CubeCount;
    private void Start()
    {
        _Spawner = GetComponentsInChildren<Spawner>();
        foreach (Spawner lPawner in _Spawner)
        {
            _TotalCube += lPawner.NSpawn;
        }
    }
    public void Select()
    {
        CubeVisual.OnWin += CubeWinCounter;
        foreach (Spawner lS in _Spawner)
        {
            lS.Select();
        }
        foreach (LevelResource lResours in levelResources)
        {
            TileUi lI = Instantiate(PathManager.GetInstance().tileUiPrefab, PathManager.GetInstance().UiTileContainer);
            lI.SetTile(lResours);
        }
    }

    public void UnSelect()
    {
        foreach (Spawner lS in _Spawner)
        {
            lS.UnSelect();
        }
        PathManager.GetInstance().ResetCube();
        PathManager.GetInstance().ResetUi();
    }

    public void OnHover()
    {
    }

    public void UnHover()
    {
    }

    private void CubeWinCounter()
    {
        _CubeCount++;
        if (_CubeCount >= _TotalCube) Win();
    }
    private void Win() => Debug.Log("Win");
}
