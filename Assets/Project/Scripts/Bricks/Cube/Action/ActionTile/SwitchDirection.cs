using UnityEngine;

public class SwitchDirection : ActionTile
{
    public override bool SetAction(CubePredictor pCube)
    {
        pCube.SetGlobalDirection(transform.forward);
        return true;    
    }
}
