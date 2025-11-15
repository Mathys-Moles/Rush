using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Cryptography;
using UnityEngine;
public enum AnimationType {/*clasique*/ None, Walk, Collide, StartFall, OnFall, Win,/*interaction*/ Teleport, Arrow, Conveyor, Spawn, Stopper, Taregt, TurnStile }

public class CubeVisual : TickListener
{
    public static CubeVisual Instance;
    private PathManager _PathManager;
    private struct LinkAnimation
    {
        public AnimationType anim;
        public Vector3 position;
    }
    [SerializeField] public float cubeSize = 1; 
    [SerializeField] public float cubeScaleOffset = 0.42f;

    private List<LinkAnimation> _Animations = new List<LinkAnimation>() { new LinkAnimation { anim = AnimationType.None, position = Vector3.zero } };
    private int _AnimationIndex = 0;
    private AnimationCube _CurrentAnimation;
    //POSITION
    public Vector3 FromPosition { get; private set; }
    public Vector3 ToPosition { get; protected set; }
    public Vector3 Direction { get; protected set; } = Vector3.zero;
    //ROTATION
    public Quaternion FromRotation { get; private set; }
    public Quaternion ToRotation { get; private set; }
    private delegate void AnimationDel(float pTime);
    private event AnimationDel _Action;

    public void Awake()
    {
        Instance = this;
    }
    protected override void Init()
    {
        base.Init();
        _PathManager = PathManager.GetInstance();
    }
    public void SetActive(bool pState)
    {
        if (pState)
        {
           ConnectToTick();
        }
        else
        {
            DisconnectOfTick();
        }
    }


    protected override void OnTick()
    {
        base.OnTick();
        AnimationSelect();
    }
    protected override void OnTickRatio(float pTime)
    {
        _Action?.Invoke(pTime);
    }
    private void AnimationSelect()
    {

        _AnimationIndex++;
        LinkAnimation lCurrent = _Animations[_AnimationIndex];
        _CurrentAnimation = _PathManager.GetAnimation(lCurrent.anim);
         PositionSet(lCurrent.position);
        _Action = ReadAnimation;
    }
    private void ReadAnimation(float pTime) => _CurrentAnimation.GetAtions()[0].Invoke(this, pTime);
  
    public void AddAnimation(AnimationType pAnimation, Vector3 pDirection) => _Animations.Add(new LinkAnimation { anim = pAnimation, position = pDirection });
    public void ChangeLast(AnimationType pAnimation)
    {
        LinkAnimation lLast = _Animations[_Animations.Count - 1];
        lLast.anim = pAnimation;
        _Animations[_Animations.Count - 1] = lLast;
    }


    private void PositionSet(Vector3 pToPosition)
    {
        FromPosition = transform.position;
        ToPosition = pToPosition;
        Direction = (pToPosition - FromPosition).normalized;
        FromRotation = transform.rotation;
    }
    public static CubeVisual Create(Vector3 pPos, Team pTeam, CubeVisual pPrefab = null)
    {
        if (pPrefab == null) pPrefab = PathManager.GetInstance().cubeVisualPrefab;
        if (pPrefab == null) return null;
        CubeVisual lCube = Instantiate(pPrefab, PathManager.GetInstance().cubeContainer);
        lCube.transform.position = pPos;
        lCube.GetComponentInChildren<Renderer>().material.color = ColorTeam.GetTeamColor(pTeam);
        return lCube;
    }
}
