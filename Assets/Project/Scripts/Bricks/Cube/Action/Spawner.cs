using UnityEngine;
public class Spawner : TickListener
{
    [SerializeField] private int _NTickFirstSpawn;
    [SerializeField] private int _NTickBetweenSpawn;
    [SerializeField] public int NSpawn;
    [SerializeField] private Team _Team = Team.blue;
    private int _TickCount = 0;
    private int _SpawnCount = 0;

    [OnEditButton] private void SetColor() => GetComponent<Renderer>().material.color = ColorTeam.GetTeamColor(_Team);
    protected override void OnTick()
    {
        _TickCount++;
        if (_TickCount < _NTickFirstSpawn) return;
        if ((_TickCount - _NTickFirstSpawn) % _NTickBetweenSpawn == 0)
        {
            _SpawnCount++;
            CubePredictor.Create(transform.position + Vector3.up,transform.forward,_Team);
            if (_SpawnCount >= NSpawn)
            {
               SetConected(false);
            }
        }
    }
    public void Reset()
    {
        _TickCount = 0;
        _SpawnCount = 0;
        SetConected(true);
    }
    public void Select()
    {
        SetConected(true);
        Reset();
    }
    public void UnSelect() => SetConected(false);
}
