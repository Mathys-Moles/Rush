using System;
using UnityEngine;

public class CubePredictor : Cube
{
    ///REF
    [SerializeField] private LayerMask _GroundTag = LayerMask.NameToLayer("Ground");
    public Team Team { get; private set; } = Team.blue;

    ///PHYSIQUE
    private RaycastHit _Hit;
    [SerializeField] private float _RayDistance;
    private bool _Run = true;
    private CubeVisual _VisualCube;
   
    protected override void Init()
    {
        base.Init();
        PositionSet();
        AddAnimation(AnimationType.Spawn);
    }
    protected override void OnTickRatio(float pTime)
    {
        base.OnTickRatio(pTime);
        transform.position = Vector3.Lerp(FromPosition, ToPosition, pTime);
    }

    protected override void OnTick()
    {
        base.OnTick();
        if (m_CountTick == 10)
        {
            _VisualCube.SetActive(true);
        }

        if (!_Run)
        {
            _Run = true;
            SetDirection(Vector3.zero);
            AddAnimation(AnimationType.None);
            return;
        }
        if (Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance, _GroundTag))
        {
            if (_Hit.collider.gameObject.CompareTag("ActionTile"))
            {
                ActionTile actionTile = _Hit.collider.gameObject.GetComponent<ActionTile>();
                if (actionTile != null)
                {
                    actionTile.SetAction(this);
                    PositionSet();
                    AddAnimation(actionTile.animationType);
                    return;
                }
            }
            if (Physics.Raycast(transform.position, transform.forward, out _Hit, _RayDistance, _GroundTag))
            {
                _Run = false;
                SetRotate();
                AddAnimation(AnimationType.Collide);
            }
            else
            {
                SetDirectionRotation(transform.forward);
                AddAnimation(AnimationType.Walk);
            }
        }
        else
        {
            SetDirection(Vector3.down);
            AddAnimation(AnimationType.OnFall, AnimationType.StartFall);
        }
    }
    public void SetNormalBehavior()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance, _GroundTag))
        {

            if (Physics.Raycast(transform.position, transform.forward, out _Hit, _RayDistance, _GroundTag))
            {
                SetRotate();
                _VisualCube.AddAnimation(AnimationType.Collide, ToPosition);
            }
            else
            {
                SetDirectionRotation(transform.forward);
                _VisualCube.AddAnimation(AnimationType.Walk, ToPosition);
            }
        }
        else
        {
            SetDirection(Vector3.down);
            _VisualCube.AddAnimation(AnimationType.OnFall, ToPosition);
        }
    }

    private void PositionSet()
    {
        FromPosition = transform.position;
        ToPosition = FromPosition + Direction;
    }
    public void SetDirectionRotation(Vector3 pDirection)
    {
        Direction = pDirection;
        transform.rotation = Quaternion.LookRotation(Direction);
        PositionSet();
    }
    public void SetDirection(Vector3 pDirection)
    {
        Direction = pDirection;
        PositionSet();
    }
    public void SetRotate()
    {
        transform.rotation = transform.rotation * Quaternion.AngleAxis(90f, Vector3.up);

        Direction = Vector3.zero;
        PositionSet();
    }
    private void OnMove(float pTime)
    {
    }
    private void AddAnimation(AnimationType pType) => _VisualCube.AddAnimation(pType, ToPosition);
    private void AddAnimation(AnimationType pNewType, AnimationType pLastType)
    {
        _VisualCube.AddAnimation(pNewType, ToPosition);
        _VisualCube.ChangeLast(pLastType);
    }
    public static CubePredictor Create(Vector3 pPos, Vector3 pDir, Team pTeam, CubePredictor pPrefab = null)
    {
        if (pPrefab == null) pPrefab = PathManager.GetInstance().cubePredictorPrefab;
        if (pPrefab == null) return null;
        CubePredictor lCube = Instantiate(pPrefab, PathManager.GetInstance().cubeContainer);
        lCube.transform.position = pPos;
        lCube.SetDirectionRotation(pDir);
        lCube.Team = pTeam;
        lCube.GetComponentInChildren<Renderer>().material.color = ColorTeam.GetTeamColor(pTeam);
        lCube._VisualCube = CubeVisual.Create(pPos, pTeam);
        return lCube;
    }
}
