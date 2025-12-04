using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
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
        public AnimationCurve globalScaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

        public AnimationCurve offsetCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);
        public AnimationCurve yPos = AnimationCurve.Linear(0f, 0f, 1f, 0f);
    }

    [SerializeField] private Curves _BeforeCurve = new();
    [SerializeField] private Curves _StartCurve = new();
    [SerializeField] private Curves _OnCurve = new();
    [SerializeField] private Curves _EndCurve = new();

    protected override void BeforeAnimation(CubeVisual pCube, float pTime)
    {
        if (!_BeforeCurve.active)
        {
            _Before = false;
            return;
        }
        if (pCube == null) return;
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

        float amount = -pCurve.scaleCurve.Evaluate(pTime); // combien tu veux écraser
        Vector3 lScale = Vector3.one;

        // Créer un vecteur de projection pour chaque axe local
        lScale.x *= 1f - Mathf.Abs(Vector3.Dot(pCube.transform.right, lBest)) * amount;
        lScale.y *= 1f - Mathf.Abs(Vector3.Dot(pCube.transform.up, lBest)) * amount;
        lScale.z *= 1f - Mathf.Abs(Vector3.Dot(pCube.transform.forward, lBest)) * amount;
        lScale += Vector3.one * pCurve.globalScaleCurve.Evaluate(pTime);
        pCube.transform.localScale = lScale;
        pCube.transform.position =
            Vector3.LerpUnclamped(pCube.FromPosition, pCube.ToPosition, pCurve.positionCurve.Evaluate(pTime))
            + Vector3.up * ((Mathf.Sqrt(2) * pCube.cubeSize - 1f) / 2f) * t * pCurve.offsetCurve.Evaluate(pTime)
            + Vector3.up * pCurve.yPos.Evaluate(pTime)
            + Vector3.up * pCurve.scaleCurve.Evaluate(pTime) * pCube.cubeScaleOffset;
    }

  
    private Vector3 GetHighestDirection(Transform pTransform)
    {
        Vector3 lBest = Vector3.zero;
        foreach (Vector3 v in new Vector3[4] { pTransform.up, -pTransform.up, pTransform.right, -pTransform.right }) if (v.y > lBest.y) lBest = v;
        return lBest;
    }
}
