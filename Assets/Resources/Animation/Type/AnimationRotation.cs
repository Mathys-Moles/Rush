using NUnit.Framework.Internal;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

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

    public override AnimationCube Init()
    {
        base.Init();
        _Before = _Start = _On = _End = true;
        BeforeAnimation(null, 0f);
        StartAnimation(null, 0f);
        OnAnimation(null, 0f);
        EndAnimation(null, 0f);
        return this;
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
        RotateCube(pCube, _BeforeCurve, pTime);
    }

    protected override void StartAnimation(CubeVisual pCube, float pTime)
    {
        if (!_StartCurve.active)
        {
            _Start = false;
            return;
        }
        if (pCube == null) return;
        Debug.Log("In Start");

        RotateCube(pCube, _StartCurve, pTime);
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

        RotateCube(pCube, _OnCurve, pTime);
    }

    protected override void EndAnimation(CubeVisual pCube, float pTime)
    {
        if (!_EndCurve.active)
        {
            _End = false;
            return;
        }
        if (pCube == null) return;
        RotateCube(pCube, _EndCurve, pTime);
    }

    private void RotateCube(CubeVisual pCube, Curves pCurve, float pTime)
    {
        float cycleAngle = pCube.transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        pCube.transform.rotation = Quaternion.LerpUnclamped(
            pCube.FromRotation,
              Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, pCube.Direction)) * pCube.FromRotation,
            pCurve.rotationCurve.Evaluate(pTime)
        );
        Vector3 lBest = GetHighestDirection(pCube.transform);

        pCube.transform.localScale = Vector3.one + new Vector3(lBest.x, lBest.y, -lBest.z) * pCurve.scaleCurve.Evaluate(pTime);

        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, pCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t
            + Vector3.up * pCurve.scaleCurve.Evaluate(pTime) * pCube.cubeScaleOffset;
    }
    private Vector3 GetHighestDirection(Transform pTransform)
    {
        Vector3 lBest = Vector3.zero;
        foreach (Vector3 v in new Vector3[4] { pTransform.up, -pTransform.up, pTransform.right, -pTransform.right }) if (v.y > lBest.y) lBest = v;
        return lBest;
    }
}
