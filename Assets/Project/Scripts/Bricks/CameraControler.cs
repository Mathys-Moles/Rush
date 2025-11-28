using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
[RequireComponent(typeof(RayCamera))]
public class CameraControler : MonoBehaviour
{
    [Header("Mouse Orbit")]
    [SerializeField] private float _Sensitivity = 2f;
    [SerializeField] private float _Inertia = 5f;
    [SerializeField] private float _MinPitch = -80f;
    [SerializeField] private float _MaxPitch = 80f;
    [SerializeField] private float _DistanceToTarget;
    [SerializeField] private float _MinVelocity;

    ///Cam
    private Transform _Target;
    private float _yaw;
    private float _pitch;
    private Vector2 _velocity;
    //Transition
    [SerializeField] private float _TimeToTransition;
    [SerializeField] private AnimationCurve _PositionCurve = AnimationCurve.Linear(0f,0f,1f,1f);
    [SerializeField] private AnimationCurve _RotationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    private Vector3 _FromPosition;
    private Vector3 _ToPosition;
    private Quaternion _FromRotation;
    private Quaternion _ToRotation;
    private float _Time;

    //Mouse Ray
    public static Action<RaycastHit> OnCollide;
    RaycastHit lHit;
    private LayerMask _Layer = 0;
    private RayCamera _Ray;
    private Action _Action;
    private ISelectable _CurrentSelected;
    private Action OnFinish;
    private void Awake() => _Ray = GetComponent<RayCamera>();
    public void SetPosition(Transform pTarget)
    {
        Reset();
        _FromPosition = transform.position;
        _ToPosition = pTarget.position;
        _FromRotation = transform.rotation;
        _ToRotation = pTarget.rotation;
        _Action += OnTransition;
        transform.SetParent(pTarget);
    }
    public void SetPosition(Vector3 pPosition,Quaternion pRotation, Action pFinish = null)
    {
        _FromPosition = transform.position;
        _ToPosition = pPosition;
        _FromRotation = transform.rotation;
        _ToRotation = pRotation;
        _Action += OnTransition;
        OnFinish = pFinish;
    }
    private void OnTransition()
    {
        _Time += Time.deltaTime;
        float lRatio = _Time / _TimeToTransition;
        transform.position = Vector3.LerpUnclamped(_FromPosition, _ToPosition, _PositionCurve.Evaluate(lRatio)); 
        transform.rotation = Quaternion.LerpUnclamped(_FromRotation, _ToRotation, _RotationCurve.Evaluate(lRatio));
        if(lRatio >= 1)
        {
            OnFinish?.Invoke();
            OnFinish = null;
            _Action -= OnTransition;
            _Time = 0;
        }
    }

    public void SetOrbit(Transform pTarget)
    {
        if (pTarget == null) return;
        _Target = pTarget;
        Vector3 lOffset = _Target.position - transform.position;
        SetPosition(_Target.position + (-lOffset.normalized * _DistanceToTarget), Quaternion.LookRotation(lOffset.normalized), SetOrbitMode);
    }
    private void SetOrbitMode()
    {
        _Action += OnOrbit;
        InputManager.HoldClick += OnHoldOrbit;
        
        Vector3 lOffset = _Target.position - transform.position;
        _yaw = Mathf.Atan2(lOffset.x, lOffset.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Asin(lOffset.y / lOffset.magnitude) * Mathf.Rad2Deg;
    }
    private void OnOrbit()
    {
        if(_velocity.magnitude >= _MinVelocity) _velocity = Vector2.Lerp(_velocity, Vector2.zero, Time.deltaTime * _Inertia);
        else _velocity = Vector2.zero;
        _yaw += _velocity.x;
        _pitch -= _velocity.y;
        _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);

        Quaternion lRotationY = Quaternion.AngleAxis(_yaw, Vector3.up);
        Quaternion lRotationX = Quaternion.AngleAxis(_pitch, Vector3.right);
        Quaternion lFinalRotation = lRotationY * lRotationX;

        Vector3 lOffsetCam = lFinalRotation * new Vector3(0, 0, -_DistanceToTarget);
        transform.position = _Target.position + lOffsetCam;
        transform.rotation = Quaternion.LookRotation(_Target.position - transform.position);
    }
    private void OnHoldOrbit()
    {
        float lMouseX = Input.GetAxis("Mouse X");
        float lMouseY = Input.GetAxis("Mouse Y");

        _yaw += lMouseX * _Sensitivity;
        _pitch -= lMouseY * _Sensitivity;
        _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);
        _velocity = new Vector2(lMouseX, lMouseY) * _Sensitivity;
    }
    public void SetRay(int pLayer)
    {
        InputManager.SimpleClick += OnClickRay;
        _Action += OnRay;
        _Layer = 1 << pLayer;
    }

    private void Update()
    {
        _Action?.Invoke();
    }

    private void OnRay()
    {
        if (_Ray.GetRay(Input.mousePosition, _Layer, out lHit))
        {
            if (lHit.collider.gameObject.TryGetComponent(out ISelectable lSelectable))
            {
                if (_CurrentSelected != lSelectable)
                {
                    if (_CurrentSelected != null) _CurrentSelected.UnHover();
                    _CurrentSelected = lSelectable;
                    _CurrentSelected.OnHover();
                }
            }
            else if (_CurrentSelected != null)
            {
                
                _CurrentSelected.UnHover();
                _CurrentSelected = null;
            }
        }
    }
    private void OnClickRay()
    {
        Debug.Log("1");
        if(lHit.collider != null)
        {
            Debug.Log(_CurrentSelected != null);

            if (_CurrentSelected != null)
            {
                
                if (_CurrentSelected is LevelManager lLevel)
                {
                    SetOrbit(lLevel.transform);
                    _Layer = 1 << LayerMask.NameToLayer("Ground");
                }
                _CurrentSelected.Select();
                _CurrentSelected = null;
            }
            else OnCollide?.Invoke(lHit);
            Debug.Log(_CurrentSelected != null);
        }
    }
    private void Reset()
    {
        if (_Action != null)
        {
            _Action = null;
            InputManager.HoldClick -= OnHoldOrbit;
            InputManager.SimpleClick -= OnClickRay;
        }
        if (_CurrentSelected != null) _CurrentSelected.UnHover();
        _CurrentSelected = null;
    }
}
