using UnityEngine;

public class Fractor : ActionTile
{
    private bool _Right = true;
    public override void SetAction(Cube pCube)
    {
        pCube.SetDirectionRotation(_Right ? transform.right : -transform.right);
        _Right = !_Right;
    }
}
