using UnityEngine;

public class DeadZone : ActionTile
{
    public override bool SetAction(CubePredictor pCube)
    {
        Destroy(pCube.gameObject);
        return true;
    }
}
