using System;
using System.Collections.Generic;
using UnityEngine;
public enum AnimationType {/*classic*/ None, Walk, Collide, Fall, Win , Lose,/*interaction*/ Teleport, Arrow, Conveyor, Spawn, Stopper, Taregt, TurnStile }

public class CubeVisual : TickListener
{
    private struct AnimationLink
    {
        public AnimationType anim;
        public Vector3 position;
    }
    //PARAMETER
    [SerializeField] public float cubeSize = 1;
    [SerializeField] public float cubeScaleOffset = 0.42f;
    //POSITION
    public Vector3 FromPosition { get; private set; }
    public Vector3 ToPosition { get; protected set; }
    public Vector3 Direction { get; protected set; } = Vector3.zero;
    //ROTATION
    public Quaternion FromRotation { get; private set; }
    public Quaternion ToRotation { get; private set; }
    //REFERENCE
    private PathManager _PathManager;
    //ANIMATION
    private List<AnimationLink> _Animations = new List<AnimationLink>() { new AnimationLink { anim = AnimationType.None, position = Vector3.zero } };
    private AnimationCube _CurrentAnimation;
    private int _AnimationIndex = 0;
    private int _AnimationCount = 0;


    private event Action<CubeVisual,float> _AnimationProcess;

    public static Action<bool> OnFinish;
    protected override void Init()
    {
        base.Init();
        _PathManager = PathManager.GetInstance();
        gameObject.SetActive(false);
    }
    public void SetActive(bool pState)
    {
        gameObject.SetActive(pState);
        if (pState) ConnectToTick();
        else DisconnectOfTick();
    }
    protected override void OnTick() => AnimationSelect();
    protected override void OnTickRatio(float pTime) => _AnimationProcess?.Invoke(this, pTime);
    private void AnimationSelect()
    {
        _AnimationIndex++;
        AnimationLink lNext = _Animations[_AnimationIndex + 1];
        if (lNext.anim == AnimationType.Lose) Lose();
        if (_AnimationIndex + 1  >= _Animations.Count - 1 && lNext.anim == AnimationType.Win) Win();
        
        if (_CurrentAnimation == null || !_CurrentAnimation.SetAction(_Animations[_AnimationIndex + 1].anim,ref _AnimationCount, ref _AnimationProcess))
        {
            _AnimationCount = 0;
            _CurrentAnimation = _PathManager.GetAnimation(lNext.anim);
            _CurrentAnimation.Init();
            _CurrentAnimation.SetAction(lNext.anim , ref _AnimationCount, ref _AnimationProcess);
        }
        if(_AnimationProcess == null)
        {
            _CurrentAnimation = _PathManager.GetAnimation(AnimationType.Walk);
            _CurrentAnimation.Init();
            _CurrentAnimation.SetAction(AnimationType.Walk,ref _AnimationCount, ref _AnimationProcess);
        }
        CalculPosition(lNext.position);
    }

    

    public void AddAnimation(AnimationType pAnimation, Vector3 pDirection) => _Animations.Add(new AnimationLink { anim = pAnimation, position = pDirection });
    public void ChangeLast(params AnimationType[] pAnimation)
    {
        for (int i = 1; i < pAnimation.Length + 1; i++)
        {
            AnimationLink lLast = _Animations[_Animations.Count - i];
            lLast.anim = pAnimation[i - 1];
            _Animations[_Animations.Count - i] = lLast;
        }
    }
    private void CalculPosition(Vector3 pToPosition)
    {
        FromPosition = transform.position;
        ToPosition = pToPosition;
        Direction = (pToPosition - FromPosition).normalized;
        FromRotation = transform.rotation;
    }
    public static CubeVisual Create(Vector3 pPos, Team pTeam, CubeVisual pPrefab = null)
    {
        if (pPrefab == null) pPrefab = PathManager.GetInstance().cubeVisualPrefab;
        if (pPrefab == null)
        {
            Debug.LogError($"Missing {nameof(CubeVisual)} prefab reference. " + $"Set '{nameof(PathManager.cubeVisualPrefab)}' in {nameof(PathManager)} or pass a prefab to Create().", PathManager.GetInstance());
            return null;
        }
        CubeVisual lCube = Instantiate(pPrefab, PathManager.GetInstance().cubeContainer);
        lCube.transform.position = pPos;
        lCube.GetComponentInChildren<Renderer>().material.color = ColorTeam.GetTeamColor(pTeam);
        return lCube;
    }

    private void Win()
    {
        OnFinish?.Invoke(true);
        Destroy(gameObject);
    }
    private void Lose()
    {
        OnFinish?.Invoke(false);
        Destroy(gameObject);
    }
}
