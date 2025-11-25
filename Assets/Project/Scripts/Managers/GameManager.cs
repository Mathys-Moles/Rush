using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField]private Transform _LvContainer;
    [SerializeField] private BetaCameraController _Camera;

    private LevelManager[] _LevelManager;
    private ISelectable _CurrentLv;

    [SerializeField] private Canvas _TileContainer;

    private void Start()
    {
        _LevelManager = _LvContainer.GetComponentsInChildren<LevelManager>();
    }
    public void SelectLevel(int pIndex)
    {
        if (_LevelManager.Length < pIndex) return;
        if(_CurrentLv != null) _CurrentLv.UnSelect();
      
        TickManager.GetInstance().Reset();
        LevelManager lLv = _LevelManager[pIndex];

        foreach(LevelResource lResource in lLv.levelResources)
        {

        }
        _CurrentLv = lLv;
        _Camera.SetTarget(lLv.transform);
        _CurrentLv.Select();
    }
    public static Action OnReset;
    public void ResetLv() => OnReset?.Invoke();

}
