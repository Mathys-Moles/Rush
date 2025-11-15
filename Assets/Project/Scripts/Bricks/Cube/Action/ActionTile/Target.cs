using UnityEngine;

public class Target : ActionTile
{
    [SerializeField] private Team _Team = Team.blue;

    protected override void Start()
    {
        base.Start();
        GetComponent<Renderer>().material.color = ColorTeam.GetTeamColor(_Team);
    }
    public override bool SetAction(CubePredictor pCube)
    {
        if(!base.SetAction(pCube)) return false;
        if (_Team == pCube.Team) Destroy(pCube.gameObject);
        return true;
    }
}
