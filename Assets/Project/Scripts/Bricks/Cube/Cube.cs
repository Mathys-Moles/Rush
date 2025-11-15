using UnityEngine;

public abstract class Cube : TickListener
{
    public Vector3 Direction { get; protected set; } = Vector3.zero;
    public Vector3 FromPosition { get; protected set; }
    public Vector3 ToPosition { get; protected set; }
    protected int m_CountTick;
    protected override void OnTick() => m_CountTick++;

}
