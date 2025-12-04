using System;
using UnityEngine;

public abstract class ActionTile : MonoBehaviour
{
    [SerializeField] public AnimationType animationType = AnimationType.None;
    [SerializeField] protected AnimationSpeedTime _Animation;
    public TileUi source;
    protected Transform m_IgnoreCube { get; private set; }
    private Action _Action;
    protected virtual void Awake() { }
    protected virtual void Start() { }
    /// <summary>
    /// Assigns an action to <paramref name="pCube"/> and automatically invokes 
    /// <c>IgnoreCube(Transform)</c> using its <see cref="Transform"/>.
    /// </summary>
    /// <param name="pCube">
    /// The cube whose action is being processed and whose <see cref="Transform"/> 
    /// will be passed to <c>IgnoreCube(Transform)</c>.
    /// </param>
    /// <returns>
    /// <c>false</c> if the cube's action is not updated; otherwise, <c>true</c>.
    /// </returns>
    public virtual bool SetAction(CubePredictor pCube)
    {
        if (pCube.transform == m_IgnoreCube) return false;
        IgnoreCube(pCube.transform);
        return true;
    }
    public void IgnoreCube(Transform pCube)
    {
        m_IgnoreCube = pCube;
        _Action += OnTick;
    }
    private void Update() => _Action?.Invoke();
    protected virtual void OnTick()
    {
        if (m_IgnoreCube == null || m_IgnoreCube.position != transform.parent.position)
        {
            _Action -= OnTick;
            m_IgnoreCube = null;
        }
    }
    public static ActionTile Create(TileData pResource, Vector3 pPosition, Quaternion pInitRotation, TileUi pSource = null)
    {
        ActionTile lTile = Instantiate(LinkTile.GetPrefab(pResource.type),
            pPosition + Vector3.up,Quaternion.AngleAxis(pResource.angle, Vector3.up) * pInitRotation,
            PathManager.GetInstance().tileContainer).GetComponentInChildren<ActionTile>();
        lTile.source = pSource;
        return lTile;
    }
    private void OnDestroy()
    {
        if (source == null) return;
        source.Release();
        source.Click();
    }

    [OnEditButton]
    public virtual void AnimationPlay()
    {
        _Animation?.Play(TickManager.DurationTicks);
    }
}
