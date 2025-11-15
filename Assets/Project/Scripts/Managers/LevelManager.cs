using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour, ISelectable
{
    public enum TypeOfTile {Arrow,Conveyor,Stopper,Teleporter,TurnStile }
    [Serializable]
    public struct LevelResource
    {
        public TypeOfTile type;
        public float angle;
        public int count;
    }
    private Spawner[] _Spawner;
   [SerializeField] public LevelResource[] levelResources;

    private void Start()
    {
        _Spawner = GetComponentsInChildren<Spawner>();
    }
    public void Select()
    {
        foreach (Spawner lS in _Spawner)
        {
            lS.Select();
        }
    }

    public void UnSelect()

    {
        foreach (Spawner lS in _Spawner)
        {
            lS.UnSelect();
        }
    }
}
