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
        if(!base.SetAction(pCube)) return false;
        if (teleporterDestination == null)
        {
            Debug.LogError("mis ref Teleporter " + gameObject.name);
            return false;
        }
        pCube.transform.position = teleporterDestination.transform.parent.position;
        pCube.SetDirection(Vector3.zero);
        teleporterDestination.IgnoreCube(pCube.transform);
        return true;
    }
}
