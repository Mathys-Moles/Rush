using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour
{
    public static event Action SimpleClick;
    public static event Action HoldClick;
    private Action DoAction;
   [SerializeField] private float _TimeForHold = 0.1f;
    private float _Time;
    [SerializeField]private int _ImputIndex = 0;
    private void Awake() => DoAction = OnGetDownInput;

    private void OnGetDownInput()
    {
        if (Input.GetMouseButton(_ImputIndex) && !EventSystem.current.IsPointerOverGameObject())
        {
            _Time += Time.deltaTime;
            if(_Time >= _TimeForHold)
            {
                DoAction = OnHold;
                _Time = 0;
            }
        }
        else if (Input.GetMouseButtonUp(_ImputIndex) && !EventSystem.current.IsPointerOverGameObject())
        {
            _Time = 0;
            SimpleClick?.Invoke();
        }
    }

    private void OnHold() 
    {
        HoldClick?.Invoke();
        if (Input.GetMouseButtonUp(_ImputIndex)) DoAction = OnGetDownInput;
    }

    private void Update()
    {
        DoAction?.Invoke();
    }
}
