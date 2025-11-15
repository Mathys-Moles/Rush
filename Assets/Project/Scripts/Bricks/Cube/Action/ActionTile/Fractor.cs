using UnityEngine;

public class Fractor : ActionTile
{
    private bool _Right = true;
    public override bool SetAction(CubePredictor pCube)
    {
        if (!base.SetAction(pCube)) return false;

        pCube.SetDirectionRotation(_Right ? pCube.transform.right : -pCube.transform.right);
        _Right = !_Right;
        return true;
    }
}
