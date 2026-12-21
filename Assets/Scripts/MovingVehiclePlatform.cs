using UnityEngine;

public class MovingVehiclePlatform : MonoBehaviour
{
    public enum MoveAxis { X, Z }

    public MoveAxis axis = MoveAxis.Z;
    public float moveDistance = 4f;
    public float speed = 3f;
    public bool faceMovementDirection = false;

    
    public bool reverse = false;

    public Collider platformCollider;

    private Vector3 _startPos;
    private Vector3 _frameDelta;
    private float _pingPongTimer;
    private float _prevPingPong;

    void Start()
    {
        _startPos = transform.position;

        if (platformCollider == null)
        {
            platformCollider = GetComponent<Collider>();
        }
    }


    void Update()
    {
        _pingPongTimer += Time.deltaTime * speed;
        float pingPongValue = Mathf.PingPong(_pingPongTimer, moveDistance * 2f) - moveDistance;

        if (reverse) pingPongValue = -pingPongValue;

        Vector3 offset = axis == MoveAxis.Z
            ? new Vector3(0f, 0f, pingPongValue)
            : new Vector3(pingPongValue, 0f, 0f);

        Vector3 oldPos = transform.position;
        transform.position = _startPos + offset;
        _frameDelta = transform.position - oldPos;   

        if (faceMovementDirection && Mathf.Abs(pingPongValue - _prevPingPong) > 0.0001f)
        {
            float sign = Mathf.Sign(pingPongValue - _prevPingPong);
            float yAngle = axis == MoveAxis.Z
                ? (sign > 0f ? 0f : 180f)
                : (sign > 0f ? 90f : -90f);
            transform.rotation = Quaternion.Euler(0f, yAngle, 0f);
        }

        _prevPingPong = pingPongValue;
    }

    
    public Vector3 GetFrameDelta()
    {
        return _frameDelta;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying ? _startPos : transform.position;
        Vector3 dir = axis == MoveAxis.Z ? Vector3.forward : Vector3.right;
        Vector3 p1 = origin - dir * moveDistance;
        Vector3 p2 = origin + dir * moveDistance;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(p1, p2);
        Gizmos.DrawSphere(p1, 0.25f);
        Gizmos.DrawSphere(p2, 0.25f);
    }
}