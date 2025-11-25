using UnityEngine;
using UnityEngine.Rendering;

public class CubePredictor : MonoBehaviour
{
    //REF
    [SerializeField] private int _TickForActivetVisual;
    [SerializeField] private LayerMask _GroundTag;
    public Team Team { get; private set; } = Team.blue;
    private CubeVisual _VisualCube;

    //Pos
    private Vector3 _ToPosition;
    private Vector3 _Direction = Vector3.zero;
    //PHYSIQUE
    private RaycastHit _Hit;
    [SerializeField] private float _RayDistance;
    private int _Count;
    private bool _Run = true;

    private void Start()
    {
        SetLocalDirection(Vector3.zero);
        AddAnimation(AnimationType.Spawn);
        TickManager.GetInstance().DoTick += OnTick;
    }
    private void OnDestroy()
    {
        TickManager.GetInstance().DoTick -= OnTick;
    }

    private void OnTick()
    {
        PositionSet();
        SetBehavior();
    }
    private void SetBehavior()
    {
        _Count++;
        if (!_Run)
        {
            _Run = true;
            SetLocalDirection(Vector3.zero);
            AddAnimation(AnimationType.None);
            return;
        }
        if (Physics.Raycast(transform.position, Vector3.down, out _Hit, _RayDistance, _GroundTag)) //Get if it's on ground
        {
            if (!SetActionTileBehavior()) //Get if it's on ActionTile
            {
                if (GetWall()) //Get if it's in front of a wall
                {
                    _Run = false;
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
            _VisualCube.ChangeLast(AnimationType.Fall, AnimationType.Fall);
            _VisualCube.AddAnimation(AnimationType.Fall, _ToPosition);
            //AddAnimation(AnimationType.Fall, AnimationType.Fall);
        }
        if(_Count >= _TickForActivetVisual)_VisualCube.SetActive(true);
    }
    private bool SetActionTileBehavior()
    {
        if (_Hit.collider.gameObject.TryGetComponent(out ActionTile lActionTile))
        {
            if (!lActionTile.SetAction(this)) return false;
            PositionCalcul();
            AddAnimation(lActionTile.animationType);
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
    public void SetRotate(float pAngle = 90f)
    {
        transform.rotation = transform.rotation * Quaternion.AngleAxis(pAngle, Vector3.up);
        _Direction = Vector3.zero;
        if (GetWall())
        {
            SetRotate();
            return;
        }
        PositionCalcul();
    }

    public void AddAnimation(AnimationType pType) => _VisualCube.AddAnimation(pType, _ToPosition);
    public void AddAnimation(AnimationType pNewType, params AnimationType[] pLastType)
    {
        _VisualCube.AddAnimation(pNewType, _ToPosition);
        _VisualCube.ChangeLast(pLastType);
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
