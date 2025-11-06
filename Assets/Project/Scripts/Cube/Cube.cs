using System;
using UnityEngine;

public class Cube : MonoBehaviour
{
    ///REF
    private TickManager _TickManager;

    ///POS
    private Vector3 _Direction;
    private Vector3 _FromPosition;
    private Vector3 _ToPosition;
    ///PHYSIQUE
    private RaycastHit _Hit;
    [SerializeField]private float _RayDistance;

    private Action<float> _OnAction;
   
    
    private void Start()
    {
        SetMove();

        _TickManager = TickManager.GetInstance();
        _TickManager.DoTick += OnTick;
        _TickManager.DoTickRatio += (float pTime) => _OnAction?.Invoke(pTime);
        _OnAction = OnMove;
    }

    private void OnTick()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance))
        {
            if(_Hit.collider.gameObject.CompareTag("ActionTile"))
            {
                ActionTile actionTile = _Hit.collider.gameObject.GetComponent<ActionTile>();
                if (actionTile != null)
                {
                    actionTile.SetAction(this);
                    SetMove();
                    return;
                }
            }
            if (Physics.Raycast(transform.position, transform.forward, out _Hit, _RayDistance))
            {
                transform.rotation = transform.rotation * Quaternion.AngleAxis(90f, Vector3.up);
                SetRotate();
            }
            else SetDirection(transform.forward);
        }
        else
        {
            SetDirection(Vector3.down);
        }
    }
    
    private void SetMove()
    {
        _FromPosition = transform.position;
        _ToPosition = _FromPosition + _Direction;
    }
    public void SetDirectionRotation(Vector3 pDirection)
    {
        _Direction = pDirection;
        transform.rotation = Quaternion.LookRotation(_Direction);
        SetMove();
    }
    public void SetDirection(Vector3 pDirection)
    {
        _Direction = pDirection;
        SetMove();
    }
    private void SetRotate()
    {
        _Direction = Vector3.zero;
        SetMove();
    }
    private void OnMove(float pTime)
    {
        transform.position = Vector3.Lerp(_FromPosition,_ToPosition, pTime);
        Debug.DrawRay(transform.position, Vector3.down, Color.green);
    }
}
