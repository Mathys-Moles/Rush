using UnityEngine;

public class AnimatedDebuger : MonoBehaviour
{
    public Vector2 pivot = Vector2.zero;
  public float angle; // en degrés
    public float size = 1f; // carré de 1x1
    private Vector3 initPos;

    public Vector3 direction;

    TickManager tickManager;

    private Vector3 _Direction;
    private Vector3 _FromPosition;
    private Vector3 _ToPosition;

    public AnimationCurve curve;
    public AnimationCurve scaleCurve;
    public float force;

    private void Start()
    {
        initPos = transform.position;
        PositionCalcul(transform.position + direction);
        tickManager = TickManager.GetInstance();
        tickManager.DoTick += Tick;

        tickManager.DoTickRatio += TickRation;

        tickManager.Play();
    }

    private void Tick()
    {
        PositionCalcul(transform.position + direction);
    }

    private void TickRation(float pTime)
    {

        float cycleAngle = transform.eulerAngles.magnitude % 90f;
        if (cycleAngle < 0) cycleAngle += 90f;
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;
        transform.rotation = Quaternion.LerpUnclamped(Quaternion.AngleAxis(0f, Vector3.Cross(Vector3.up, _Direction)), Quaternion.AngleAxis(90f, Vector3.Cross(Vector3.up, _Direction)), curve.Evaluate(pTime));
        // 1. Déterminer l’axe le plus vertical en espace monde (comme tu le fais déjà)
        Matrix4x4 m = transform.localToWorldMatrix;
        Vector3 right = m.GetColumn(0);
        Vector3 up = m.GetColumn(1);
        Vector3 forward = m.GetColumn(2);

        float ay = Mathf.Abs(up.y);
        float ry = Mathf.Abs(right.y);
        float fy = Mathf.Abs(forward.y);

        Vector3 best = up;
        float bestY = ay;
        if (ry > bestY) { bestY = ry; best = right; }
        if (fy > bestY) best = forward;
        if (best.y < 0f) best = -best;
        float s = scaleCurve.Evaluate(pTime);

        Vector3 bestLocal = transform.InverseTransformDirection(best).normalized;


        Vector3 scale = Vector3.one;
        scale += new Vector3(bestLocal.x, bestLocal.y, -bestLocal.z)  * s;

        transform.localScale = scale;

        transform.position = Vector3.LerpUnclamped(_FromPosition, _ToPosition, curve.Evaluate(pTime)) + (Vector3.up * ((Mathf.Sqrt(2) * size - 1) / 2f) * t) + Vector3.up * s * force;

        // Debug.DrawRay(transform.position, best * 100f, Color.yellow);
    }
    private void PositionCalcul(Vector3 pToPosition)
    {

        _FromPosition = transform.position;
        _ToPosition = pToPosition;
        _Direction = (pToPosition - _FromPosition).normalized;
    }
    private void UpSate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            initPos = transform.position;
            angle = 0f;
        }
        //transform.position = RotateAroundPivot(initPos,direction, angle);

        // Gestion du mouvement alternatif
        float cycleAngle = angle % 90f;        // angle dans le cycle de 90°
        if (cycleAngle < 0) cycleAngle += 90f; // gérer les angles négatifs

        // Calcul du facteur de montée/descente
        float t = cycleAngle <= 45f ? cycleAngle / 45f : 1f - (cycleAngle - 45f) / 45f;

        // Appliquer le mouvement vertical_OffsetY = ((Mathf.Sqrt(2) * size - 1) / 2f);
       // transform.position = Vector3.LerpUnclamped(initPos, initPos + Vector3.up * (((Mathf.Sqrt(2) * size - 1) / 2f) * Mathf.Sin(Mathf.PI * _Ratio)) t);
    }
    public Vector3 RotateAroundPivot(Vector3 pPosition,Vector3 pDirection, float pAngle)
    {
        pDirection = pDirection.normalized;
        Vector3 lPivot = pPosition + ((pDirection + Vector3.down) * 0.5f);
        pAngle -= 45f;
        float lRadian = Mathf.Deg2Rad * pAngle;
        float lCos = Mathf.Cos(lRadian) * size;
        float lSin = Mathf.Sin(lRadian) * size;
        Vector3 lPos = new Vector3(pDirection.x * lSin, lCos, pDirection.z * lSin) + lPivot;
        return lPos;
    }
}
