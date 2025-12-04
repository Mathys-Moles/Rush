using UnityEngine;

public class Teleporter : ActionTile
{
    [SerializeField] public Teleporter teleportDestination;

    protected override void Awake()
    {
        base.Awake();
        if (teleportDestination != null) teleportDestination.teleportDestination = this;
    }
    public override bool SetAction(CubePredictor pCube)
    {
        if (pCube.transform == m_IgnoreCube) return false;
        if (teleportDestination == null && !GetTeleporter()) return false;
        pCube.transform.position = teleportDestination.transform.parent.position;
        pCube.SetLocalDirection(Vector3.zero);
        teleportDestination.IgnoreCube(pCube.transform);
        return true;
    }
    private bool GetTeleporter()
    {
        teleportDestination = FindFirstObjectByType<Teleporter>();
        return teleportDestination != null;
    }
    [OnEditButton]
    public  void AnimationFinish()
    {
        _Animation?.Play(TickManager.DurationTicks,1);
    }
}
