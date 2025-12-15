using UnityEngine;

public class SimpleLife : MonoBehaviour
{
    [SerializeField] private float _YMax;
    [SerializeField] private float _YMin;
    [SerializeField] private float _XMax;
    [SerializeField] private float _XMin;
    [SerializeField] private float _ZMax;
    [SerializeField] private float _ZMin;

    [SerializeField] private float _MaxRotation;
    [SerializeField] private float _MaxSpeed;
    [SerializeField] private float _MinSpeed;
    [SerializeField] private float _MaxRotationSpeed;
    [SerializeField] private float _MinRotationSpeed;
    [SerializeField] private float _SpeedChange;
    [SerializeField] private float _SpeedRotationChange;


    private float _SpeedX;
    private float _SpeedY;
    private float _SpeedZ;
    private float _SpeedRotation;


    private Quaternion _InitRotation;
    private float randValue;
    private void Awake()
    {
        _InitRotation = transform.rotation;
        randValue = Random.Range(0f, 600f);
    }
    private void OnWillRenderObject()
    {
        SpeedIncrementation(ref _SpeedX);
        SpeedIncrementation(ref _SpeedY);
        SpeedIncrementation(ref _SpeedZ);
        RotationSpeedIncrementation(ref _SpeedRotation);

        transform.rotation = Quaternion.AngleAxis(_SpeedRotation, transform.right) * _InitRotation;
        Vector3 lPos = transform.localPosition;
        transform.localPosition = new Vector3(Mathf.Clamp(lPos.x + _SpeedX * Time.deltaTime,_XMin,_XMax), Mathf.Clamp(lPos.y + _SpeedY * Time.deltaTime, _YMin, _YMax), Mathf.Clamp(lPos.z + _SpeedZ * Time.deltaTime, _ZMin, _ZMax));
    }

    private void SpeedIncrementation(ref float pSpeed)
    {
        pSpeed = Mathf.Clamp(pSpeed + _SpeedChange * Random.Range(-1f, 1f), _MinSpeed, _MaxSpeed);
    }
    private void RotationSpeedIncrementation(ref float pSpeed)
    {
        pSpeed = Mathf.Clamp(pSpeed + _SpeedRotationChange * Mathf.Sin(Time.time + randValue), _MinRotationSpeed, _MaxRotationSpeed);
    }
}
