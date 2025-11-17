using UnityEngine;
[CreateAssetMenu(fileName = "DebugerS", menuName = "Scriptable Objects/DebugerS")]

public class DebugerS : AnimationCube
{
    protected override void BeforeAnimation(CubeVisual pCube, float pTime)
    {
        Debug.Log("Before "+_Before);
        _Before = true;
    }
    protected override void StartAnimation(CubeVisual pCube, float pTime)
    {
        _Start = true;
        Debug.Log("Start "+_Start);
    }
    protected override void OnAnimation(CubeVisual pCube, float pTime)
    {
        _On = true;
        Debug.Log("On "+_On);
    }
    protected override void EndAnimation(CubeVisual pCube, float pTime)
    {
        _End = true;
        Debug.Log("End "+_End);
    }

}
