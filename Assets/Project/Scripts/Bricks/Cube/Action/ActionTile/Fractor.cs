using UnityEngine;

public class Fractor : ActionTile
{
    private bool _Right = true;
    private void OnEnable()
    {
        GameManager.OnReset += Reset;
    }
    private void OnDisable()
    {
        GameManager.OnReset -= Reset;
    }
    private void Reset()
    {
        _Right = true;
    }
    public override bool SetAction(CubePredictor pCube)
    {
        if (!base.SetAction(pCube)) return false;
        pCube.SetGlobalDirection(_Right ? pCube.transform.right : -pCube.transform.right);
        _Right = !_Right;
        return true;
    }
}
