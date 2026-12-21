using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private Vector3 lastPosition;
    private float speed;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (animator == null || Time.deltaTime <= 0f) return;

        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        lastPosition = transform.position;

        float current = delta.magnitude / Time.deltaTime;
        speed = Mathf.Lerp(speed, current, 15f * Time.deltaTime);

        animator.speed = speed > 0.2f ? 1f : 0f;
    }
}