using System;
using UnityEngine;
[RequireComponent(typeof(Camera))]
public class RayCamera : MonoBehaviour
{
    [SerializeField]private float _DistanceToRay;
    private Camera _Cam;

    private void Awake() => _Cam = GetComponent<Camera>();
    public bool GetRay(Vector3 pPosition , LayerMask pLayer , out RaycastHit pHit) => Physics.Raycast(_Cam.ScreenPointToRay(pPosition), out pHit, _DistanceToRay, pLayer);

}
