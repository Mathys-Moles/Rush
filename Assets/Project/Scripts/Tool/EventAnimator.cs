using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
[System.Serializable]
public class EventAnimator : MonoBehaviour
{
    [Serializable]
    private struct Animation
    {
        public SerializableAction<float, float> action;
        public float time;
    }
    [SerializeField] private Animation[] animations;
    private int _Index;
    private float _ElapsedTime;
    private Coroutine _Coroutine;
    public void Play()
    {
        if (_Coroutine != null) return;
        _Index = 0;
        _ElapsedTime = 0;
        _Coroutine = StartCoroutine(OnAnimation());
        Debug.Log("pess");
    }
    private IEnumerator OnAnimation()
    {
        while (_Index < animations.Length)
        {
            Animation current = animations[_Index];
            float duration = current.time;
            while (_ElapsedTime < duration)
            {
                _ElapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(_ElapsedTime / duration);
                current.action?.GetAction()?.Invoke(t);
                if (current.action?.GetAction() == null) Debug.LogWarning("Action not found for animation " + _Index);
                yield return null;
            }

            _Index++;
            _ElapsedTime = 0f;
        }
        _Coroutine = null;
        yield break;
    }

}
