using System.Collections.Generic;
using UnityEngine;
using System;

public class RandStickMan : MonoBehaviour
{
    [Serializable]
    private struct AnimPos
    {
        public Quaternion[] rotations;
    }
    [SerializeField] private Color _MaxColor;
    [SerializeField] private Color _MinColor;
    [SerializeField] private List<AnimPos> _Rotations = new();

    [OnEditButton]
    private void AddPos()
    {
        AnimPos lPos = new AnimPos();
        lPos.rotations = TraverseRotation(transform).ToArray();
        _Rotations.Add(lPos);
    }
    [OnEditButton]
    private void RandPos()
    {
        Color lColor = Color.Lerp(_MinColor, _MaxColor, UnityEngine.Random.Range(0f, 1f));
        AnimPos lRota = _Rotations[UnityEngine.Random.Range(0, _Rotations.Count)];
        List<Transform> lTrans = TraverseTransform(transform);
        for (int i = 0; i < lTrans.Count; i++)
        {
            lTrans[i].rotation = lRota.rotations[i];
            lTrans[i].GetComponent<Renderer>().material.color = lColor;
        }
    }
    public List<Quaternion> TraverseRotation(Transform t)
    {
        List<Quaternion> lRotation = new();

        for (int i = 0; i < t.childCount; i++)
        {
            Transform child = t.GetChild(i);

            lRotation.Add(child.rotation);

            lRotation.AddRange(TraverseRotation(child));
        }

        return lRotation;
    }
    public List<Transform> TraverseTransform(Transform t)
    {
        List<Transform> lRotation = new();

        for (int i = 0; i < t.childCount; i++)
        {
            Transform child = t.GetChild(i);
            lRotation.Add(child);
            lRotation.AddRange(TraverseTransform(child));
        }
        return lRotation;
    }

}
