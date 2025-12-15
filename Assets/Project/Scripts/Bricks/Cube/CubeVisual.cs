using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
public enum AnimationType {/*classic*/ None, Walk, Collide, Fall, Win, Lose,/*interaction*/ Teleport, Arrow, Conveyor, Spawn, Stopper, Taregt, TurnStile }

public class CubeVisual : TickListener
{
    private struct AnimationLink
    {
        public AnimationType anim;
        public Vector3 position;
        public ActionTile animationTile;
    }
    //PARAMETER
    [SerializeField] public float cubeSize = 1;
    [SerializeField] public float cubeScaleOffset = 0.42f;
    [SerializeField] public AudioSource Boom;

    //POSITION
    public Vector3 FromPosition { get; private set; }
    public Vector3 ToPosition { get; protected set; }
    public Vector3 Direction { get; protected set; } = Vector3.zero;
    //ROTATION
    public Quaternion FromRotation { get; private set; }
    public Quaternion ToRotation { get; private set; }
    //REFERENCE
    [SerializeField]private int _MaterialIndex;
    [SerializeField] private Material _TheamMaterial;
    private PathManager _PathManager;
    //ANIMATION
    private List<AnimationLink> _Animations = new List<AnimationLink>() { new AnimationLink { anim = AnimationType.None, position = Vector3.zero, animationTile = null } };
    private AnimationCube _CurrentAnimation;
    private int _AnimationIndex = 0;
    private int _AnimationCount = 0;


    private event Action<CubeVisual, float> _AnimationProcess;

    public static Action<bool, Vector3> OnFinish;
    protected override void Init()
    {
        base.Init();
        _PathManager = PathManager.GetInstance();
    }
    protected override void OnTick() => AnimationSelect();
    private void Start()
    {
        transform.position += Vector3.up * 10f;
        transform.DOMove(transform.position - Vector3.up * 10.4f, 0.15f);
        transform.DOScaleY(0.4f, 0.2f);

    }
    protected override void OnTickRatio(float pTime) => _AnimationProcess?.Invoke(this, pTime);
    private void AnimationSelect()
    {
        _AnimationIndex++;
        AnimationLink lNext = _Animations[_AnimationIndex + 1];
        lNext.animationTile?.AnimationPlay();
        Boom?.Play();
        if (GetFinsh(lNext)) return;

        if (_CurrentAnimation == null || !_CurrentAnimation.SetAction(lNext.anim, ref _AnimationCount, ref _AnimationProcess)) 
            SetAnimation(lNext.anim);
        if (_AnimationProcess == null)
            SetAnimation(AnimationType.Walk);

        CalculPosition(lNext.position);
    }

    private void SetAnimation(AnimationType pAnimation)
    {
        _AnimationCount = 0;
        _CurrentAnimation = _PathManager.GetAnimation(pAnimation).Init();
        _CurrentAnimation.SetAction(pAnimation, ref _AnimationCount, ref _AnimationProcess);
    }
    private bool GetFinsh(AnimationLink pNextAnimation)
    {
        if (pNextAnimation.anim == AnimationType.Lose)
        {
            Lose();
            return true;
        }
        if (pNextAnimation.anim == AnimationType.Win && _AnimationIndex + 1 >= _Animations.Count - 1)
        {
            Win();
            return true;
        }
        return false;
    }
    public void AddAnimation(AnimationType pAnimation, Vector3 pDirection,ActionTile pActionTile = null) => _Animations.Add(new AnimationLink { anim = pAnimation, position = pDirection, animationTile = pActionTile });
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
        Renderer lRend = lCube.GetComponentInChildren<Renderer>();
        Material[] mats = lRend.materials;
        mats[lCube._MaterialIndex] = new Material(mats[lCube._MaterialIndex]);
        lRend.materials = mats;
        mats[lCube._MaterialIndex].color = ColorTeam.GetTeamColor(pTeam);
        return lCube;
    }
    private void Win()
    {
        Finish(true);
        Destroy(gameObject);
    }
    private void Lose()
    {
        Finish(false);
        Destroy(gameObject);
    }
    private void Finish(bool pState) => OnFinish?.Invoke(pState, transform.position);
}
