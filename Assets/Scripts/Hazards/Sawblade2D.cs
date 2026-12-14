using UnityEngine;

public class Sawblade2D : MonoBehaviour
{
    [Header("Spin Settings")]
    [SerializeField] private bool spin = true;
    [SerializeField] private float spinSpeed = 360f;

    [Header("Patrol Settings")]
    [SerializeField] private bool moveBetweenPoints = false;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float waitAtEndpoint = 0.2f;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private Vector2 localOffsetA = new Vector2(-2f, 0f);
    [SerializeField] private Vector2 localOffsetB = new Vector2(2f, 0f);

    private Vector3 _worldPointA;
    private Vector3 _worldPointB;
    private Vector3 _targetPoint;
    private float _waitTimer;

    private void Awake()
    {
        if (pointA != null && pointB != null)
        {
            _worldPointA = pointA.position;
            _worldPointB = pointB.position;
        }
        else
        {
            Vector3 origin = transform.position;
            _worldPointA = origin + (Vector3)localOffsetA;
            _worldPointB = origin + (Vector3)localOffsetB;
        }

        _targetPoint = _worldPointB;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (spin)
        {
            transform.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);
        }

        if (moveBetweenPoints)
        {
            UpdatePatrol();
        }
    }

    private void UpdatePatrol()
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.deltaTime;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _targetPoint, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, _targetPoint) <= 0.01f)
        {
            transform.position = _targetPoint;
            _targetPoint = (_targetPoint == _worldPointB) ? _worldPointA : _worldPointB;
            _waitTimer = waitAtEndpoint;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 a = pointA != null ? pointA.position : transform.position + (Vector3)localOffsetA;
        Vector3 b = pointB != null ? pointB.position : transform.position + (Vector3)localOffsetB;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireSphere(a, 0.15f);
        Gizmos.DrawWireSphere(b, 0.15f);
    }
}