using System;
using UnityEngine;

public class CubePredictor : MonoBehaviour
{
    //REF
    [SerializeField] private LayerMask _GroundTag;
    public Team Team { get; private set; } = Team.blue;
    private CubeVisual _VisualCube;

    //Pos
    private Vector3 _ToPosition;
    private Vector3 _Direction = Vector3.zero;
    //PHYSIQUE
    private RaycastHit _Hit;
    [SerializeField] private float _RayDistance;

    private bool _Run = true;
    private void Start()
    {
        PositionSet();
        AddAnimation(AnimationType.Spawn);
    }
  
    private void Update()
    {
        transform.position = _ToPosition;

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
    private void OnDestroy()
    {
        _VisualCube.SetActive(true);
    }
    public void SetNormalBehavior()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance, _GroundTag))
        {

            if (Physics.Raycast(transform.position, transform.forward, out _Hit, _RayDistance, _GroundTag))
            {
                SetRotate();
                _VisualCube.AddAnimation(AnimationType.Collide, _ToPosition);
            }
            else
            {
                SetDirectionRotation(transform.forward);
                _VisualCube.AddAnimation(AnimationType.Walk, _ToPosition);
            }
        }
        else
        {
            SetDirection(Vector3.down);
            _VisualCube.AddAnimation(AnimationType.OnFall, _ToPosition);
        }
    }

    private void PositionSet() => _ToPosition = transform.position + _Direction;
    public void SetDirectionRotation(Vector3 pDirection)
    {
        _Direction = pDirection;
        transform.rotation = Quaternion.LookRotation(_Direction);
        PositionSet();
    }
    public void SetDirection(Vector3 pDirection)
    {
        _Direction = pDirection;
        PositionSet();
    }
    public void SetRotate()
    {
        transform.rotation = transform.rotation * Quaternion.AngleAxis(90f, Vector3.up);
        _Direction = Vector3.zero;
        PositionSet();
    }
    
    private void AddAnimation(AnimationType pType) => _VisualCube.AddAnimation(pType, _ToPosition);
    private void AddAnimation(AnimationType pNewType, AnimationType pLastType)
    {
        _VisualCube.AddAnimation(pNewType, _ToPosition);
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
        lCube._VisualCube = CubeVisual.Create(pPos, pTeam);
        return lCube;
    }
}
