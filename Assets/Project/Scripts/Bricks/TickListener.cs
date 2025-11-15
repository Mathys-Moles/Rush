using System;
using UnityEngine;

public class TickListener : MonoBehaviour
{
    [SerializeField] private bool _AutoStart;
    private TickManager _TickManager;
    public bool IsConnected { get; private set; }
    protected virtual void Start() => Init();
    protected virtual void OnDestroy() => DisconnectOfTick();

    protected virtual void Init()
    {
        _TickManager = TickManager.GetInstance();
        if (_AutoStart) ConnectToTick();
    }
    protected void ConnectToTick()
    {
        if (IsConnected) return;
        IsConnected = true;
        _TickManager.DoTick += HandleTick;
        _TickManager.DoTickRatio += HandleTickRatio;
    }
    protected void DisconnectOfTick()
    {
        if (!IsConnected) return;
        IsConnected = false;
        _TickManager.DoTick -= HandleTick;
        _TickManager.DoTickRatio -= HandleTickRatio;
    }

    private void HandleTick() => OnTick();
    private void HandleTickRatio(float pTime) => OnTickRatio(pTime);
    /// <summary>Call at each tick</summary>
    protected virtual void OnTick() { }
    /// <summary>
    /// Called every frame between ticks to report progress, from 0 to 1.
    /// </summary>
    /// <param name="pTime">
    /// Normalized progress between two ticks (0 = start, 1 = end).
    /// </param>
    /// <remarks>
    /// Use this method to interpolate values smoothly between ticks.
    /// </remarks>
    /// 
    protected virtual void OnTickRatio(float pTime) { }


}
