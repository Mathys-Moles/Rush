using UnityEngine;

public class SwitchDirection : ActionTile
{
    public override void SetAction(Cube pCube)
    {
        pCube.SetDirectionRotation(transform.forward);
    }
}
