using UnityEngine;

public class AnimatedP : MonoBehaviour
{
    Quaternion init;
    Quaternion initPan;
    Vector3 a;
    [SerializeField] private Transform _Paneau;
    [SerializeField] private CanvasManager _CanvasManager;
    [SerializeField] private CanvasGroup titel;
    [SerializeField] private CanvasGroup newCanvas;

    public void Init(float pTime, float pAngle) => init = transform.rotation;
    public void InitPaneau(float pTime, float pAngle)
    {
        initPan = _Paneau.rotation;
        a = _Paneau.forward;
    }
    public void SetTitel(float p,float a) => _CanvasManager.SetCanvas(titel);
    public void SetNew(float p, float a) => _CanvasManager.SetCanvas(newCanvas);


    public void Rotate(float pTime, float pAngle)
    {
        transform.rotation = Quaternion.AngleAxis(pAngle * pTime, transform.forward) * init;
    }
    //public void RotateUp(float pTime, float pAngle)
    //{
    //    _Paneau.localRotation = Quaternion.AngleAxis(pAngle * pTime, _Paneau.up) * initPan;
    //}
    public void RotateUp(float pTime, float pAngle)
    {
        _Paneau.rotation = Quaternion.AngleAxis(pAngle * pTime, a) * initPan;
    }
}
