using System;
using UnityEngine;

public class BetaCameraController : MonoBehaviour
{

    [SerializeField]
    private LayerMask _SelectMasque;
    [SerializeField] private float _DistanceToRay = 1000f;

    [Header("Distance & Speed")]
    [SerializeField] private float _DistanceToTarget = 5f;
    [SerializeField] private float _MinDistance = 2f;
    [SerializeField] private float _MaxDistance = 15f;
    [SerializeField] private float _ScrollSensitivity = 5f;

    [Header("Mouse Orbit")]
    [SerializeField] private float _Sensitivity = 2f;
    [SerializeField] private float _Inertia = 5f; 
    [SerializeField] private float _MinPitch = -80f;
    [SerializeField] private float _MaxPitch = 80f;

    private Transform _Target;
    private float _yaw;
    private float _pitch;

    private Vector2 _velocity;

    private Camera _Camera;
    private void Awake()
    {
        _Camera = GetComponent<Camera>();
    }

    private void Update()
    {
        OnUserUse();
    }
    public void SetTarget(Transform target)
    {
        if (target == null) return;
        _Target = target;

        Vector3 offset = transform.position - _Target.position;
        _yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Asin(offset.y / offset.magnitude) * Mathf.Rad2Deg;
    }
    private void OnUserUse()
    {
        HandleMouseOrbit(); //
        HandleMouseZoom();  //---
        HandleSelectBlock(); //~~
    }

    private ISelectable _CurrentSelected;
    private void HandleSelectBlock()
    {
        Vector3 lMousePos = Input.mousePosition;
        Ray ray = _Camera.ScreenPointToRay(lMousePos);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _DistanceToRay , _SelectMasque))
        {
            if (hit.collider.gameObject.TryGetComponent(out ISelectable lSelectable))
            {
                if (_CurrentSelected == lSelectable) return;
                if(_CurrentSelected != null) _CurrentSelected.UnSelect();
                _CurrentSelected = lSelectable;
                _CurrentSelected.Select();
                return;
            }
        }

            if (_CurrentSelected != null)
            {
                _CurrentSelected.UnSelect();
                _CurrentSelected = null;
            }

    }

    private void HandleMouseOrbit()
    {
        if (_Target == null) return;

        bool mouseHeld = Input.GetMouseButton(1);

        if (mouseHeld)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // Mise à jour de l’angle
            _yaw += mouseX * _Sensitivity;
            _pitch -= mouseY * _Sensitivity;
            _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);

            
            _velocity = new Vector2(mouseX, mouseY) * _Sensitivity;
        }
        else
        {
            
            _velocity = Vector2.Lerp(_velocity, Vector2.zero, Time.deltaTime * _Inertia);
            _yaw += _velocity.x;
            _pitch -= _velocity.y;
            _pitch = Mathf.Clamp(_pitch, _MinPitch, _MaxPitch);
        }

       
        Quaternion rotationY = Quaternion.AngleAxis(_yaw, Vector3.up);
        Quaternion rotationX = Quaternion.AngleAxis(_pitch, Vector3.right);
        Quaternion finalRotation = rotationY * rotationX;

        
        Vector3 offsetCam = finalRotation * new Vector3(0, 0, -_DistanceToTarget);
        transform.position = _Target.position + offsetCam;
        transform.rotation = Quaternion.LookRotation(_Target.position - transform.position);
    }

    private void HandleMouseZoom()
    {
        if (_Target == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            _DistanceToTarget -= scroll * _ScrollSensitivity;
            _DistanceToTarget = Mathf.Clamp(_DistanceToTarget, _MinDistance, _MaxDistance);
            Quaternion rotationY = Quaternion.AngleAxis(_yaw, Vector3.up);
            Quaternion rotationX = Quaternion.AngleAxis(_pitch, Vector3.right);
            Quaternion finalRotation = rotationY * rotationX;

            Vector3 offsetCam = finalRotation * new Vector3(0, 0, -_DistanceToTarget);
            transform.position = _Target.position + offsetCam;
            transform.rotation = Quaternion.LookRotation(_Target.position - transform.position);
        }
        if (_Camera.orthographic) _Camera.orthographicSize = _DistanceToTarget;
    }
}
