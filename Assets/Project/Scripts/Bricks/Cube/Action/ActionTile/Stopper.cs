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
            pCube.SetNormalBehavior();
            return false;
        }
        
        _Count++;
        if(_Count > _StopTime)
        {
            _Count = 0;
            IgnoreCube(pCube.transform);
            pCube.SetNormalBehavior();
            return true;
        }
        pCube.SetDirection(Vector3.zero);
        return false;
    }
}
