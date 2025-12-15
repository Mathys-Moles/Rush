using UnityEngine;
using System;
using System.Collections.Generic;

public class CubePredictor : MonoBehaviour
{
    //REF
    [SerializeField] private int _TickForActivetVisual;
    [SerializeField] private LayerMask _GroundTag;

    public Team Team { get; private set; } = Team.blue;
    public CubeVisual _VisualCube;

    //Pos
    private Vector3 _ToPosition;
    private Vector3 _Direction = Vector3.zero;
    //PHYSIQUE
    private RaycastHit _Hit;
    [SerializeField] private float _RayDistance;
    [SerializeField] private float _CollideRange = 0.5f;
    private int _Count;
    private bool _Run = true;

    private Action DoAction;
    public static List<CubePredictor> cubes = new();

    private void Start()
    {
        SetLocalDirection(Vector3.zero);
        AddAnimation(AnimationType.Spawn);

        SetAction();
    }
    private void OnEnable()
    {
        cubes.Add(this);
        TickManager.DoTick += OnTick;
    }
    private void OnDisable()
    {
        UnSetAction();
        cubes.Remove(this);
    }
    private void SetAction()
    {
        DoAction += PositionSet;
        DoAction += SetBehavior;
        DoAction += VisualLauncher;
    }
    private void UnSetAction()
    {
        DoAction = null;
    }
    private void VisualLauncher()
    {
        _Count++;
        if (_Count < _TickForActivetVisual) return;
        _VisualCube.SetConected(true);
        DoAction -= VisualLauncher;
    }
    private void OnTick() => DoAction?.Invoke();
    private void SetBehavior()
    {
        if (!_Run) //See if Cube is in pause
        {
            _Run = true;
            SetLocalDirection(Vector3.zero);
            AddAnimation(AnimationType.None);
            return;
        }
        if (GetFloor())
        {
            if (!SetActionTileBehavior()) //Get if it's on ActionTile
            {
                if (GetWall())
                {
                    SetRotate();
                    AddAnimation(AnimationType.Collide);
                }
                else
                {
                    SetGlobalDirection(transform.forward);
                    AddAnimation(AnimationType.Walk);
                }
            }
        }
        else
        {
            SetLocalDirection(Vector3.down);
            AddAnimation(AnimationType.Fall, null, AnimationType.Fall, AnimationType.Fall);
        }

        CheakCollide();
    }
    private bool SetActionTileBehavior()
    {
        if (_Hit.collider.gameObject.TryGetComponent(out ActionTile lActionTile))
        {
            if (!lActionTile.SetAction(this)) return false;
            PositionCalcul();
            if(lActionTile.animationType == AnimationType.Teleport)
                AddAnimation(AnimationType.Teleport, lActionTile, AnimationType.Teleport);
            else AddAnimation(lActionTile.animationType, lActionTile);
            return true;
        }
        return false;
    }

    private void PositionCalcul() => _ToPosition = transform.position + _Direction;
    private void PositionSet() => transform.position = _ToPosition;
    public void SetGlobalDirection(Vector3 pDirection)
    {
        _Direction = pDirection;
        transform.rotation = Quaternion.LookRotation(_Direction);
        PositionCalcul();
    }
    public void SetLocalDirection(Vector3 pDirection)
    {
        _Direction = pDirection;
        PositionCalcul();
    }

    private bool GetWall() => Physics.Raycast(transform.position, transform.forward, out _Hit, _RayDistance, _GroundTag);
    private bool GetFloor() => Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance, _GroundTag);
    private bool CheakCollide()
    {
        foreach(CubePredictor lC in cubes)
        {
            if(lC == this) continue;
            float lDistance = (lC.transform.position - transform.position).magnitude;
            if (lDistance <= _CollideRange)
            {
                AddAnimation(AnimationType.Lose, null, AnimationType.Lose);
                lC.AddAnimation(AnimationType.Lose, null, AnimationType.Lose);
                return true;
            }
        }
        return false;
    }
    public void SetRotate(float pAngle = 90f)
    {
        _Run = false;
        _Direction = Vector3.zero;
        for(int i = 0; i <= 3;i++)
        {
            transform.rotation = transform.rotation * Quaternion.AngleAxis(pAngle, Vector3.up);
            if (!GetWall())
            {
                PositionCalcul();
                return;
            }
        }
        AddAnimation(AnimationType.Lose , null, AnimationType.Lose, AnimationType.Lose);
        Destroy(gameObject);
    }

    public void AddAnimation(AnimationType pType , ActionTile pAction = null)
    {
        if (_VisualCube == null) return;
        _VisualCube.AddAnimation(pType, _ToPosition, pAction);
    }
    public void AddAnimation(AnimationType pNewType, ActionTile pAction, params AnimationType[] pLastType)
    {
        if(_VisualCube == null) return;
        _VisualCube.ChangeLast(pLastType);
        _VisualCube.AddAnimation(pNewType, _ToPosition , pAction);
    }
    public static CubePredictor Create(Vector3 pPos, Vector3 pDir, Team pTeam, CubePredictor pPrefab = null)
    {
        if (pPrefab == null) pPrefab = PathManager.GetInstance().cubePredictorPrefab;
        if (pPrefab == null)
        {
            Debug.LogError($"Missing CubePredictor prefab reference. " + $"Set '{nameof(PathManager.cubePredictorPrefab)}' in PathManager or pass a prefab to Create().", PathManager.GetInstance());
            return null;
        }
        CubePredictor lCube = Instantiate(pPrefab, PathManager.GetInstance().cubeContainer);
        lCube.transform.position = pPos;
        lCube.SetGlobalDirection(pDir);
        lCube.Team = pTeam;
        lCube._VisualCube = CubeVisual.Create(pPos, pTeam);
        return lCube;
    }
}
