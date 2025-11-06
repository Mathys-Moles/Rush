using UnityEngine;

public class Conveyor : ActionTile
{
    public override void SetAction(Cube pCube)
    {
        pCube.SetDirection(transform.forward);
    }
}
