using System;
using UnityEngine;

public class TickManager : Playable
{
    [SerializeField] private float _DurationBetweenTicks;
    private float _ElapsedTime;

    public static event Action DoTick;
    public static event Action<float> DoTickRatio;
    public static float DurationTicks { get; private set; } = 1f;


    private void Update()
    {
       if(m_Run) Tick();
    }
    private void Tick()
    {
        _ElapsedTime += Time.deltaTime;
        if(DurationTicks + _DurationBetweenTicks < _ElapsedTime)
        {
            _ElapsedTime = 0f;
            DoTick?.Invoke();
        }
        DoTickRatio?.Invoke(Mathf.Clamp(_ElapsedTime / DurationTicks, 0f, 1f));
    }
    public void SetDurationTick(float pValue) => DurationTicks = pValue;
    public void Reset() => _ElapsedTime = 0f;
}
