using System;
using UnityEngine;

public abstract class ActionTile : MonoBehaviour
{
    [SerializeField] public AnimationType animationType = AnimationType.None;

    protected Transform m_IgnoreCube { get; private set; }
    protected TickManager m_TickManager;
    private Action _Action;
    protected virtual void Awake(){gameObject.tag = "ActionTile";}

    protected virtual void Start()
    {
        m_TickManager = TickManager.GetInstance();
    }
    public virtual bool SetAction(CubePredictor pCube)
    {
        if(pCube.transform == m_IgnoreCube) return false;
        IgnoreCube(pCube.transform);
        return true;    
    }

    public void IgnoreCube(Transform pCube)
    {
        m_IgnoreCube = pCube;
        _Action += OnTick;
    }
    private void Update()
    {
        _Action?.Invoke();
    }
    protected virtual void OnTick()
    {

        if (m_IgnoreCube == null || m_IgnoreCube.position != transform.parent.position)
        {
            _Action -= OnTick;
            m_IgnoreCube = null;
        }
    }
}
