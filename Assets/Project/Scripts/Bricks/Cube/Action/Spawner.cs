using System;
using UnityEditor.SceneManagement;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private int _NTickFirstSpawn;
    [SerializeField] private int _NTickBetweenSpawn;
    [SerializeField] private int _NSpawn;
    [SerializeField] private Team _Team = Team.blue;
    private int _TickCount = 0;
    private int _SpawnCount = 0;
    private bool _Finish = false;

    private void Start()
    {
        GetComponent<Renderer>().material.color = ColorTeam.GetTeamColor(_Team);
        
    }

    private void OnTick()
    {
        if (_Finish) return;
        _TickCount++;
        if (_TickCount < _NTickFirstSpawn) return;
        if ((_TickCount - _NTickFirstSpawn) % _NTickBetweenSpawn == 0)
        {
            _SpawnCount++;
            CubePredictor.Create(transform.position + Vector3.up,transform.forward,_Team);
            if (_SpawnCount >= _NSpawn) _Finish = true; //TickManager.GetInstance().DoTick -= OnTick;
        }
    }

    public void Reset()
    {
        _TickCount = 0;
        _SpawnCount = 0;
        _Finish = false;
    }

    public void Select()
    {
        TickManager.GetInstance().DoTick += OnTick;
        Debug.Log("Select");
    }

    public void UnSelect()
    {
        TickManager.GetInstance().DoTick -= OnTick;
        Reset();
    }
}
