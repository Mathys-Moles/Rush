using System;
using Unity.VisualScripting;
using UnityEngine;

public abstract class AnimationCube : ScriptableObject
{
    public AnimationType type;

    protected int m_Count = 0;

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

    public bool SetAction(AnimationType pType, ref Action<CubeVisual,float> pAction)
    {

        if (pType != type)
        {
            Debug.Log(_End+" is _End");
            if (_End && !_Exit)
            {
                pAction = EndAnimation;
                _Exit = true;
                Debug.Log("Exit" + type.ToString());
                return true;
            }
            Debug.Log("Exit becos Change " + type.ToString());
            Init();
            pAction = BeforeAnimation;
            return false;
        }
        if (m_Count == 2)
        {
            pAction = _Phases[m_Count];
            Debug.Log("sucess " + m_Count);
            return true;
        }
        while (m_Count <= 2)
        {
            if (IsPhaseActive(m_Count))
            {
                pAction = _Phases[m_Count];
                Debug.Log("sucess " + m_Count);
                m_Count++;
                return true; // ici
            }
            Debug.Log("faild " + m_Count);
            m_Count++;
        }
        Init();
        return false;
    }
    public virtual void Init()
    {
        _Exit = false;
        //m_CurrentAnimation = BeforeAnimation;
        m_Count = 0;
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
