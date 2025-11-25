using UnityEngine;

public class Conveyor : ActionTile
{
    public override bool SetAction(CubePredictor pCube)
    {
        if (!base.SetAction(pCube)) return false;

        pCube.SetLocalDirection(transform.forward);
        return true;
    }
}
