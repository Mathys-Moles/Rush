using UnityEngine;

public class DeadZone : ActionTile
{
    public override bool SetAction(CubePredictor pCube)
    {
        if (!base.SetAction(pCube)) return false;
        Destroy(pCube.gameObject);
        return true;
    }
}
