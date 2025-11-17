using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimationRotation", menuName = "Scriptable Objects/AnimationRotation")]

public class AnimationRotation : AnimationCube
{
    [Serializable]
    private class Curves
    {
        public bool active;
        public AnimationCurve rotationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        public AnimationCurve positionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        public AnimationCurve scaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
    }

    [SerializeField] private Curves _BeforeCurve = new();
    [SerializeField] private Curves _StartCurve = new();
    [SerializeField] private Curves _OnCurve = new();
    [SerializeField] private Curves _EndCurve = new();

    public override void Init()
    {
        base.Init();
        _Before = _Start = _On = _End = true;
    }
    protected override void BeforeAnimation(CubeVisual pCube, float pTime)
    {
        if (!_BeforeCurve.active)
        {
            _Before = false;
            return;
        }
        if (pCube == null) return;
        Debug.Log("In Before");
        float cycleAngle = pCube.transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        pCube.transform.rotation = Quaternion.LerpUnclamped(
            pCube.FromRotation,
           Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, pCube.Direction)) * pCube.FromRotation,
            _BeforeCurve.rotationCurve.Evaluate(pTime)
        );

        Matrix4x4 m = pCube.transform.localToWorldMatrix;
        Vector3 right = m.GetColumn(0);
        Vector3 up = m.GetColumn(1);
        Vector3 forward = m.GetColumn(2);

        float ay = Mathf.Abs(up.y);
        float ry = Mathf.Abs(right.y);
        float fy = Mathf.Abs(forward.y);

        Vector3 best = up;
        float bestY = ay;
        if (ry > bestY) { bestY = ry; best = right; }
        if (fy > bestY) best = forward;
        if (best.y < 0f) best = -best;

        float s = _BeforeCurve.scaleCurve.Evaluate(pTime);
        Vector3 bestLocal = pCube.transform.InverseTransformDirection(best).normalized;

        Vector3 scale = Vector3.one;
        scale += new Vector3(bestLocal.x, bestLocal.y, -bestLocal.z) * s;

        pCube.transform.localScale = scale;

        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, _BeforeCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t
            + Vector3.up * s * pCube.cubeScaleOffset;
    }

    protected override void StartAnimation(CubeVisual pCube, float pTime)
    {
        if(!_StartCurve.active)
        {
            _Start = false;
            return;
        }
        if (pCube == null) return;
        Debug.Log("In Start");

        float cycleAngle = pCube.transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        pCube.transform.rotation = Quaternion.LerpUnclamped(
            pCube.FromRotation,
            pCube.FromRotation * Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, pCube.Direction)),
            _StartCurve.rotationCurve.Evaluate(pTime)
        );

        Matrix4x4 m = pCube.transform.localToWorldMatrix;
        Vector3 right = m.GetColumn(0);
        Vector3 up = m.GetColumn(1);
        Vector3 forward = m.GetColumn(2);

        float ay = Mathf.Abs(up.y);
        float ry = Mathf.Abs(right.y);
        float fy = Mathf.Abs(forward.y);

        Vector3 best = up;
        float bestY = ay;
        if (ry > bestY) { bestY = ry; best = right; }
        if (fy > bestY) best = forward;
        if (best.y < 0f) best = -best;

        float s = _StartCurve.scaleCurve.Evaluate(pTime);
        Vector3 bestLocal = pCube.transform.InverseTransformDirection(best).normalized;

        Vector3 scale = Vector3.one;
        scale += new Vector3(bestLocal.x, bestLocal.y, -bestLocal.z) * s;

        pCube.transform.localScale = scale;

        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, _StartCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t
            + Vector3.up * s * pCube.cubeScaleOffset;
    }

    protected override void OnAnimation(CubeVisual pCube, float pTime)
    {
        if (!_OnCurve.active)
        {
            _On = false;
            return;
        }
        if (pCube == null) return;
        Debug.Log("In On");

        float cycleAngle = pCube.transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        pCube.transform.rotation = Quaternion.LerpUnclamped(
            pCube.FromRotation,
            pCube.FromRotation * Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, pCube.Direction)),
            _OnCurve.rotationCurve.Evaluate(pTime)
        );

        Matrix4x4 m = pCube.transform.localToWorldMatrix;
        Vector3 right = m.GetColumn(0);
        Vector3 up = m.GetColumn(1);
        Vector3 forward = m.GetColumn(2);

        float ay = Mathf.Abs(up.y);
        float ry = Mathf.Abs(right.y);
        float fy = Mathf.Abs(forward.y);

        Vector3 best = up;
        float bestY = ay;
        if (ry > bestY) { bestY = ry; best = right; }
        if (fy > bestY) best = forward;
        if (best.y < 0f) best = -best;

        float s = _OnCurve.scaleCurve.Evaluate(pTime);
        Vector3 bestLocal = pCube.transform.InverseTransformDirection(best).normalized;

        Vector3 scale = Vector3.one;
        scale += new Vector3(bestLocal.x, bestLocal.y, -bestLocal.z) * s;

        pCube.transform.localScale = scale;

        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, _OnCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t
            + Vector3.up * s * pCube.cubeScaleOffset;
    }

    protected override void EndAnimation(CubeVisual pCube, float pTime)
    {
        if (!_EndCurve.active)
        {
            _End = false;
            return;
        }
        if (pCube == null) return;
        Debug.Log("In End");

        float cycleAngle = pCube.transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        pCube.transform.rotation = Quaternion.LerpUnclamped(
            pCube.FromRotation,
            pCube.FromRotation * Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, pCube.Direction)),
            _EndCurve.rotationCurve.Evaluate(pTime)
        );

        Matrix4x4 m = pCube.transform.localToWorldMatrix;
        Vector3 right = m.GetColumn(0);
        Vector3 up = m.GetColumn(1);
        Vector3 forward = m.GetColumn(2);

        float ay = Mathf.Abs(up.y);
        float ry = Mathf.Abs(right.y);
        float fy = Mathf.Abs(forward.y);

        Vector3 best = up;
        float bestY = ay;
        if (ry > bestY) { bestY = ry; best = right; }
        if (fy > bestY) best = forward;
        if (best.y < 0f) best = -best;

        float s = _EndCurve.scaleCurve.Evaluate(pTime);
        Vector3 bestLocal = pCube.transform.InverseTransformDirection(best).normalized;

        Vector3 scale = Vector3.one;
        scale += new Vector3(bestLocal.x, bestLocal.y, -bestLocal.z) * s;

        pCube.transform.localScale = scale;

        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, _EndCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t
            + Vector3.up * s * pCube.cubeScaleOffset;
    }
}
