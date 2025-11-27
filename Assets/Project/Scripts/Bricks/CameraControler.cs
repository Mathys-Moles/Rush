using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
[RequireComponent(typeof(RayCamera))]
public class CameraControler : MonoBehaviour
{
    private RayCamera _Ray;
    private Action _Action;
    public LayerMask _Layer = 0;
    private ISelectable _CurrentSelected;
    private ISelectable _CurrentLevel;


    [Header("Mouse Orbit")]
    [SerializeField] private float _Sensitivity = 2f;
    [SerializeField] private float _Inertia = 5f;
    [SerializeField] private float _MinPitch = -80f;
    [SerializeField] private float _MaxPitch = 80f;
    [SerializeField] private float _DistanceToTarget;

    private Transform _Target;
    private float _yaw;
    private float _pitch;

    private Vector2 _velocity;

    private LayerMask _LVLayer;
    private LayerMask _GroundLayer;

    private void OnEnable()
    {
        _Ray = GetComponent<RayCamera>();
    }
    public void SetPosition(Transform pTarget)
    {
        _Action = null;
        if (_CurrentLevel != null) _CurrentLevel.UnSelect();
        if (_CurrentSelected != null) _CurrentSelected.UnHover();
        _CurrentLevel = null;
        _CurrentSelected = null;
        transform.position = pTarget.position;
        transform.rotation = pTarget.rotation;
    }
    public void SetOrbit(Transform pTarget)
    {
        if (pTarget == null) return;
        _Target = pTarget;

        Vector3 offset = transform.position - _Target.position;
        _yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Asin(offset.y / offset.magnitude) * Mathf.Rad2Deg;
        _Action += OnOrbit;
    }
    public void OnOrbit()
    {
        if (Input.GetMouseButton(1))
        {
            float lMouseX = Input.GetAxis("Mouse X");
            float lMouseY = Input.GetAxis("Mouse Y");

            _yaw += lMouseX * _Sensitivity;
            _pitch -= lMouseY * _Sensitivity;
            _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);


            _velocity = new Vector2(lMouseX, lMouseY) * _Sensitivity;
        }
        else
        {

            _velocity = Vector2.Lerp(_velocity, Vector2.zero, Time.deltaTime * _Inertia);
            _yaw += _velocity.x;
            _pitch -= _velocity.y;
            _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);
        }


        Quaternion lRotationY = Quaternion.AngleAxis(_yaw, Vector3.up);
        Quaternion lRotationX = Quaternion.AngleAxis(_pitch, Vector3.right);
        Quaternion lFinalRotation = lRotationY * lRotationX;


        Vector3 lOffsetCam = lFinalRotation * new Vector3(0, 0, -_DistanceToTarget);
        transform.position = _Target.position + lOffsetCam;
        transform.rotation = Quaternion.LookRotation(_Target.position - transform.position);
    }
    public void SetRay(int pLayer)
    {
        _Action += OnRay;
        _Layer = 1 << pLayer;
    }

    private void Update()
    {
        _Action?.Invoke();
    }
    public static Action<RaycastHit> OnCollide;


    private void OnRay()
    {
        if (_Ray.GetRay(Input.mousePosition, _Layer, out RaycastHit lHit))
        {
            if (lHit.collider.gameObject.TryGetComponent(out ISelectable lSelectable))
            {
                if (_CurrentSelected != lSelectable)
                {
                    if (_CurrentSelected != null) _CurrentSelected.UnHover();
                    _CurrentSelected = lSelectable;
                    _CurrentSelected.OnHover();
                }
                if (Input.GetMouseButtonDown(0))
                {
                    if (lSelectable is LevelManager)
                    {
                        SetOrbit(lHit.collider.gameObject.transform);
                        _Layer = 1 << LayerMask.NameToLayer("Ground");
                        _CurrentLevel = lSelectable;
                    }
                    _CurrentSelected.Select();
                    _CurrentSelected = null;
                }
            }
            else if (Input.GetMouseButtonDown(0)) OnCollide?.Invoke(lHit);
            else if (_CurrentSelected != null)
            {
                _CurrentSelected.UnHover();
                _CurrentSelected = null;
            }


        }
        
    }
    private void OnDisable()
    {
    }

}
