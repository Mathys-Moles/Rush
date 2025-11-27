using UnityEngine;

public class Target : ActionTile
{
    [SerializeField] private Team _Team = Team.blue;
    [OnEditButton] private void SetColor() => GetComponent<Renderer>().material.color = ColorTeam.GetTeamColor(_Team);
    public override bool SetAction(CubePredictor pCube)
    {
        if (_Team == pCube.Team) Destroy(pCube.gameObject);
        return true;
    }
}
