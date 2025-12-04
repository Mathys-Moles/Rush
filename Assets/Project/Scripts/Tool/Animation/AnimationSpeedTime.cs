using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationSpeedTime : MonoBehaviour
{
    [SerializeField] private float _Delay;
    private float _ResponsiveDelay;

    private Animator _Animator;
    private float _Time;
    private int _AnimClipIndex;
    private float _EleapsedTime;
    private void Awake() => _Animator = GetComponent<Animator>();
    public void Play(float pTime , int pAnimClipIndex = 0)
    {
        _Time = pTime;
        _AnimClipIndex = pAnimClipIndex;

        _ResponsiveDelay = _Delay * pTime;
        if (_Delay == 0) Play();
        else StartCoroutine(AnimationDelay());
    }
    public IEnumerator AnimationDelay()
    {
        while (_EleapsedTime < _ResponsiveDelay)
        {
            _EleapsedTime += Time.deltaTime;
            yield return null;
        }
        _EleapsedTime = 0;
        Play();
    }
    private void Play()
    {
        AnimationClip lClip = _Animator.runtimeAnimatorController.animationClips[_AnimClipIndex];
        _Animator.speed = lClip.length / _Time;
        _Animator.Play(lClip.name, 0, 0);
    }
}
