using UnityEngine;

public class Teleporter : ActionTile
{
    [SerializeField] public Teleporter teleporterDestination;

    protected override void Awake()
    {
        base.Awake();
        if (teleporterDestination != null)
        {
            teleporterDestination.teleporterDestination = this;
        }
    }
    public override bool SetAction(CubePredictor pCube)
    {
        if (pCube.transform == m_IgnoreCube)
        {
            return false;
        }
        if (teleporterDestination == null)
        {
            Debug.LogError("mis ref Teleporter " + gameObject.name);
            return false;
        }
        pCube.transform.position = teleporterDestination.transform.parent.position;
        pCube.SetLocalDirection(Vector3.zero);
        teleporterDestination.IgnoreCube(pCube.transform);
        return true;
    }
}
