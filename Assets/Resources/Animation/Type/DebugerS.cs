using System;
using UnityEngine;
using UnityEngine.UIElements;

public class DebugerS : MonoBehaviour
{
    Quaternion init;
    public void Init(float pTime, float pAngle) => init = transform.rotation;
    public void RotateRight(float pTime,float pAngle)
    {
        transform.rotation = Quaternion.AngleAxis(pAngle * pTime,transform.up) * init;
    }
    public void RotateUp(float pTime, float pAngle)
    {
        transform.rotation = Quaternion.AngleAxis(pAngle * pTime, init * Vector3.forward) * init;
    }
}
