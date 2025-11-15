using UnityEngine;

public class SwitchDirection : ActionTile
{
    public override bool SetAction(CubePredictor pCube)
    {
        if (!base.SetAction(pCube)) return false;

        pCube.SetDirectionRotation(transform.forward);
        return true;    
    }
}
