using System;
using UnityEngine;

public class AnimationCube : ScriptableObject
{
    public AnimationType type;
    public virtual Action<CubeVisual, float>[] GetAtions()
    {
        return new Action<CubeVisual, float>[1] { OnAnimation };
    }
    public virtual void BeforeAnimation(CubeVisual pCube, float pTime) { }
    public virtual void StartAnimation(CubeVisual pCube, float pTime) { }
    public virtual void OnAnimation(CubeVisual pCube, float pTime) { }
    public virtual void EndAnimation(CubeVisual pCube, float pTime) { }
}
