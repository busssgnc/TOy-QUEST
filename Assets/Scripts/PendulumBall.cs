using UnityEngine;

public class PendulumBall : MonoBehaviour
{
    public Transform pivot;
    public Vector3 swingDirection = Vector3.right;
    public float swingAngle = 60f;
    public float swingSpeed = 1.5f;
    public float startOffset = 0f;
    public float hitRadius = 1.5f;
    public float pushForce = 12f;

    Vector3 startVector;
    Quaternion startRotation;
    Transform player;
    CharacterController playerController;
    float lastHitTime;

    void Start()
    {
        startVector = transform.position - pivot.position;
        startRotation = transform.rotation;

        GameObject p = GameObject.FindWithTag("Player");
        player = p.transform;
        playerController = p.GetComponent<CharacterController>();
    }

    void Update()
    {
        float angle = Mathf.Sin((Time.time + startOffset) * swingSpeed) * swingAngle;

        Vector3 dir = swingDirection;
        dir.y = 0f;
        dir.Normalize();

        Quaternion rot = Quaternion.AngleAxis(angle, Vector3.Cross(Vector3.down, dir));

        transform.position = pivot.position + rot * startVector;
        transform.rotation = rot * startRotation;

        CheckHit();
    }

    void CheckHit()
    {
        if (Time.time - lastHitTime < 1f) return;

        Vector3 playerCenter = playerController != null ? playerController.bounds.center : player.position;

        if (Vector3.Distance(transform.position, playerCenter) < hitRadius)
        {
            lastHitTime = Time.time;

            Vector3 pushDir = playerCenter - transform.position;
            pushDir.y = 0f;
            pushDir.Normalize();

            player.GetComponent<PlayerMovement>().Push(pushDir * pushForce);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}