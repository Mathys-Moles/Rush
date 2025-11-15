using System;
using System.Linq;
using UnityEngine;

public class TickManager : Playable
{
    #region Singelton
    private static TickManager _Instance;
    public static TickManager GetInstance()
    {
        if (_Instance == null)
        {
          GameObject lObject = new GameObject(nameof(TickManager));
          lObject.AddComponent<TickManager>();
        }
        return _Instance;
    }
    private void SetInstance()
    {
        if(_Instance == null)
        {
            _Instance = this;
            return;
        }
        else
        {
            Debug.Log($"an instance of {nameof(TickManager)} already exists");
            Destroy(this);
        }
    }
    #endregion
    private float _ElapsedTime = 0f;
    [SerializeField] private float _DurationTicks = 1f;
    [SerializeField] private float _DurationBetweenTicks = 0f;
    private float _Ratio;

    public event Action DoTick;
    public event Action<float> DoTickRatio;


    private void Awake()
    {
        SetInstance();
    }
   
    private void Update()
    {
       if(m_Run) Tick();
    }

    private void Tick()
    {
        _ElapsedTime += Time.deltaTime;
        if(_DurationTicks + _DurationBetweenTicks < _ElapsedTime)
        {
            _ElapsedTime = 0f;
            DoTick?.Invoke();
        }
        _Ratio = Mathf.Clamp(_ElapsedTime / _DurationTicks,0f,1f);
        DoTickRatio?.Invoke(_Ratio);
    }

    public void Reset()
    {
        _ElapsedTime = 0f;
        Debug.Log(nameof(TickManager) + " " + _ElapsedTime);
    }
}
