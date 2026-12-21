using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
   
    [SerializeField] private float chaseRange = 18f;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float orbitDistance = 6f;
    [SerializeField] private float patrolDistance = 5f;

   
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float turnSpeed = 8f;

   
    [SerializeField, Range(0f, 1f)] private float lookAtPlayer = 0.5f;

    private Animator animator;
    private Transform player;
    private Vector3 pointA;
    private Vector3 pointB;
    private bool goingToB = true;
    private bool attacking;
    private float side = 1f;
    private string currentAnim = "";

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        pointA = transform.position;
        pointB = pointA + transform.forward * patrolDistance;
    }

    private void Update()
    {
        float distance = player != null
            ? Flat(player.position - transform.position).magnitude
            : Mathf.Infinity;

        if (distance > chaseRange)
        {
            attacking = false;
            Patrol();
            return;
        }

        ChaseAndCircle(distance);

      
        attacking = distance <= (attacking ? attackRange + 1f : attackRange);
        PlayAnim(attacking ? "Shoot" : "Run");
    }

    private void ChaseAndCircle(float distance)
    {
        Vector3 toPlayer = Flat(player.position - transform.position).normalized;
        if (toPlayer == Vector3.zero) toPlayer = transform.forward;

       
        float closeness = Mathf.Clamp((distance - orbitDistance) / 2f, -1f, 1f);
        float circleAmount = 1f - Mathf.Abs(closeness);
        Vector3 around = Vector3.Cross(Vector3.up, toPlayer);

        Vector3 direction = toPlayer * closeness + around * side * circleAmount;

        if (!TryMove(direction, runSpeed))
        {
           
            side = -side;
            direction = around * side;
            if (!TryMove(direction, runSpeed))
            {
                direction = around * -side;
                TryMove(direction, runSpeed);
            }
        }

        Turn(Vector3.Slerp(direction.normalized, toPlayer, lookAtPlayer));
    }

    private void Patrol()
    {
        Vector3 target = goingToB ? pointB : pointA;
        Vector3 toTarget = Flat(target - transform.position);

        if (toTarget.magnitude < 0.3f || !TryMove(toTarget, walkSpeed))
            goingToB = !goingToB;
        else
            Turn(toTarget);

        PlayAnim("Walk");
    }

    private bool TryMove(Vector3 direction, float speed)
    {
        direction = Flat(direction).normalized;
        if (direction == Vector3.zero) return false;

        bool blocked = Physics.SphereCast(transform.position, 0.3f, direction,
            out RaycastHit hit, 0.8f, ~0, QueryTriggerInteraction.Ignore)
            && !hit.transform.CompareTag("Player");

        if (blocked) return false;

        transform.position += direction * speed * Time.deltaTime;
        return true;
    }

    private void Turn(Vector3 direction)
    {
        direction = Flat(direction);
        if (direction.sqrMagnitude < 0.001f) return;

        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
    }

    private void PlayAnim(string stateName)
    {
        if (animator == null) return;
        AnimatorStateInfo now = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(0);
        if (currentAnim == stateName && (now.IsName(stateName) || next.IsName(stateName))) return;
        currentAnim = stateName;

        if (animator.HasState(0, Animator.StringToHash(stateName)))
            animator.CrossFadeInFixedTime(stateName, 0.15f);
        else
            Debug.LogWarning("Animator'da bu isimde kutu yok: " + stateName);
    }

    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }
}