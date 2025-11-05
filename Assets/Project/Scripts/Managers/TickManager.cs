using System;
using System.Linq;
using UnityEngine;

public class TickManager : MonoBehaviour
{
    #region Singelton
    private static TickManager Instance;
    public static TickManager GetInstance()
    {
        if (Instance == null)
        {
          GameObject lObject = new GameObject(nameof(TickManager));
          lObject.AddComponent<TickManager>();
        }
        return Instance;
    }
    private void SetInstance()
    {
        if(Instance == null)
        {
            Instance = this;
            return;
        }
        else
        {
            Debug.Log($"an instance of {nameof(TickManager)} already exists");
            Destroy(this);
        }
    }
    #endregion
    [SerializeField] TickTrackReader tickReader;

    private float _ElapsedTime = 0f;
    [SerializeField] private float _DurationTicks = 1f;
    [SerializeField] private float _DurationBetweenTicks = 0f;
    private float _Ratio;

    public Action DoTick;
    public Action<float> DoTickRatio;

    private int index;
    private int Index { 
        get { return index; }
        set {
             index = value;
            _DurationTicks = tickReader.ticks[index % tickReader.ticks.Length];
        }
    }

    private void Awake()
    {
        SetInstance();
    }
    private void Start()
    {
        _DurationTicks = tickReader.ticks[1];
    }
    private void Update()
    {
        Tick();
    }

    private void Tick()
    {
        _ElapsedTime += Time.deltaTime;
        if(_DurationTicks < _ElapsedTime)
        {
            _ElapsedTime = 0f;
            Index++;
            DoTick?.Invoke();
        }
        _Ratio = Mathf.Clamp(_ElapsedTime / _DurationTicks,0f,1f);
        DoTickRatio?.Invoke(_Ratio);
    }
}
