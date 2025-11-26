using System;
using Unity.VisualScripting;
using UnityEngine;

public abstract class AnimationCube : ScriptableObject
{
    public AnimationType type;


    protected bool _Before { get; set; } = true;
    protected bool _Start { get; set; } = true;
    protected bool _On { get; set; } = true;
    protected bool _End { get; set; } = true;

    protected bool _Exit = false;

    protected Action<CubeVisual, float> m_CurrentAnimation;

    private readonly Action<CubeVisual, float>[] _Phases;

    protected AnimationCube()
    {
        _Phases = new Action<CubeVisual, float>[]
        {
            BeforeAnimation,
            StartAnimation,
            OnAnimation,
        };
        BeforeAnimation(null, 0f);
        StartAnimation(null, 0f);
        OnAnimation(null, 0f);
        EndAnimation(null, 0f);
        Init();
    }

    public bool SetAction(AnimationType pType,ref int pCount, ref Action<CubeVisual,float> pAction)
    {

        if (pType != type)
        {
            if (_End && !_Exit)
            {
                pAction = EndAnimation;
                _Exit = true;
                return true;
            }
            Init();
            pCount = 0;
            pAction = null;
            return false;
        }
        if (pCount == 2)
        {
            pAction = _Phases[pCount];
            return true;
        }
        while (pCount <= 2)
        {
            if (IsPhaseActive(pCount))
            {
                pAction = _Phases[pCount];
                pCount++;
                return true;
            }
            pCount++;
        }
        Init();
        pCount = 0;

        pAction = null;
        return false;
    }
    public virtual AnimationCube Init()
    {
        _Exit = false;
        return this;
        //m_CurrentAnimation = BeforeAnimation;
    }
    public virtual Action<CubeVisual, float> GetActions()
    {
        return m_CurrentAnimation;
    }

    private bool IsPhaseActive(int i)
    {
        return i switch
        {
            0 => _Before,
            1 => _Start,
            2 => _On,
            _ => _On
        };
    }
    protected virtual void BeforeAnimation(CubeVisual pCube, float pTime)
    {
        _Before = false;
    }

    protected virtual void StartAnimation(CubeVisual pCube, float pTime)
    {
        _Start = false;
    }

    protected virtual void OnAnimation(CubeVisual pCube, float pTime)
    {
        _On = false;
    }

    protected virtual void EndAnimation(CubeVisual pCube, float pTime)
    {
        _End = false;
    }
}
