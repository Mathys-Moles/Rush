using NUnit.Framework.Internal;
using UnityEngine;

public class Stopper : ActionTile
{
    [SerializeField] private int _StopTime = 2;
    private int _Count = 0;
    public override bool SetAction(CubePredictor pCube)
    {
        if (pCube.transform == m_IgnoreCube)
        {
            return false;
        }
        
        _Count++;
        if(_Count > _StopTime)
        {
            _Count = 0;
            IgnoreCube(pCube.transform);
            return false;
        }
        pCube.SetLocalDirection(Vector3.zero);
        return true;
    }
}
