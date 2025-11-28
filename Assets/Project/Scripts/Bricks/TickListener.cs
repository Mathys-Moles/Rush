using UnityEngine;

public class TickListener : MonoBehaviour
{
    [SerializeField] private bool _AutoStart = true;
    public bool IsConnected { get; private set; }
    protected virtual void OnEnable() => Init();
    protected virtual void OnDisable() => DisconnectOfTick();
    protected virtual void Init()
    {
        if (_AutoStart) ConnectToTick();
    }
    public void SetConected(bool pState)
    {
        if (pState) ConnectToTick();
        else DisconnectOfTick();
    }
    protected void ConnectToTick()
    {
        if (IsConnected) return;
        IsConnected = true;
        TickManager.DoTick += OnTick;
        TickManager.DoTickRatio += OnTickRatio;
    }
    protected void DisconnectOfTick()
    {
        if (!IsConnected) return;
        IsConnected = false;
        TickManager.DoTick -= OnTick;
        TickManager.DoTickRatio -= OnTickRatio;
    }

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
