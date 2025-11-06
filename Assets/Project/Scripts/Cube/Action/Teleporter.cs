using UnityEngine;

public class Teleporter : ActionTile
{
    [SerializeField] public Teleporter teleporterDestination;
    private void Awake()
    {
        base.Awake();
        if(teleporterDestination != null)
        {
            teleporterDestination.teleporterDestination = this;
        }
    }
    public override void SetAction(Cube pCube)
    {
        if(teleporterDestination == null)
        {
            Debug.LogError("mis ref Teleporter " + gameObject.name);
            return;
        }
        pCube.transform.position = teleporterDestination.transform.position + Vector3.up;

    }
}
