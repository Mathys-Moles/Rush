using UnityEngine;

public class Stopper : ActionTile
{
    [SerializeField] private int _StopTime = 2;
    private int _Count = 0;
    public override void SetAction(Cube pCube)
    {
        _Count++;
        Debug.Log(_Count > _StopTime);
        if(_Count > _StopTime)
        {
            _Count = 0;
            pCube.SetDirection(pCube.transform.forward);
            return;
        }
        Debug.Log("stop");
        pCube.SetDirection(Vector3.zero);
    }
}
