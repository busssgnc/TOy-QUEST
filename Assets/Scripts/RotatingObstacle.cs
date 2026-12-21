using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    public float rotateSpeed = 90f;

    public Vector3 rotateAxis = Vector3.up;

    void Update()
    {
        transform.Rotate(rotateAxis * rotateSpeed * Time.deltaTime, Space.Self);
    }

    public Vector3 GetSurfaceVelocity(Vector3 point)
    {
        Vector3 worldAxis = transform.TransformDirection(rotateAxis).normalized;
        Vector3 omega = worldAxis * rotateSpeed * Mathf.Deg2Rad;
        Vector3 r = point - transform.position;
        Vector3 v = Vector3.Cross(omega, r);

        v.y = 0f;
        return v;
    }
}