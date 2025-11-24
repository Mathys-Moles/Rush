using System;
using UnityEngine;

public abstract class ActionTile : MonoBehaviour
{
    [SerializeField] public AnimationType animationType = AnimationType.None;
    public TileUi source;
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
    public static ActionTile Creat(LevelResource pResource,Vector3 pPosition, Quaternion pInitRotation, TileUi pSource = null)
    {
        Transform lT = Instantiate(LinkTile.GetPrefab(pResource.type), PathManager.GetInstance().cubeContainer);
        ActionTile lTile = lT.GetComponentInChildren<ActionTile>();
        lT.transform.position = pPosition + Vector3.up;
        lT.transform.rotation = Quaternion.AngleAxis(pResource.angle, Vector3.up) * pInitRotation;
        lTile.source = pSource;
        return lTile;
    }
    private void OnDestroy()
    {
        if (source != null) source.Count++;
    }
}
