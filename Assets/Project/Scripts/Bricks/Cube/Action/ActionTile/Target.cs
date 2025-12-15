using UnityEngine;

public class Target : ActionTile
{
    [SerializeField] private Team _Team = Team.blue;
    [SerializeField] private Material _Material = null;
    [SerializeField] private ParticleSystem _ParticleSystem = null;
    [OnEditButton] private void SetColor() => _Material.color = ColorTeam.GetTeamColor(_Team);
    public override bool SetAction(CubePredictor pCube)
    {
        if (_Team == pCube.Team)
        {
            Destroy(pCube.gameObject);
            _Animation?.Play(TickManager.DurationTicks,0);
        }
        return true;
    }

    [OnEditButton]
    public override void AnimationPlay()
    {
        _Animation?.Play(TickManager.DurationTicks,1);
        _ParticleSystem?.Play();
    }
}
