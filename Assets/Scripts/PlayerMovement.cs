using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 9f;

    public float jumpHeight = 4f;
    public float gravity = -25f;
    public int maxJumps = 2;
    public float fallLimit = -10f;

    public Transform cameraTransform;

   
    public int maxHealth = 100;
    public int health;

    
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.3f;
    public float playerBulletSpeed = 15f;
    public float bulletRange = 60f;
    public int bulletDamage = 20;
    public float aimAngle = 90f;
    public AudioClip shootSound;

    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 startPosition;
    int jumpCount = 0;
    float fireTimer;
    MovingVehiclePlatform currentPlatform;
    RotatingObstacle currentRotator;
    Vector3 rotatorPoint;
    Vector3 pushVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (controller == null)
        {
            controller = gameObject.AddComponent<CharacterController>();
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        startPosition = transform.position;
        health = maxHealth;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Move();
        CheckFall();
        HandleFire();
    }

    void Move()
    {
        if (currentPlatform != null)
        {
            controller.Move(currentPlatform.GetFrameDelta());
            currentPlatform = null;
        }

        if (pushVelocity.sqrMagnitude > 0.01f)
        {
            controller.Move(pushVelocity * Time.deltaTime);
            pushVelocity = Vector3.Lerp(pushVelocity, Vector3.zero, 5f * Time.deltaTime);
        }

        if (currentRotator != null)
        {
            controller.Move(currentRotator.GetSurfaceVelocity(rotatorPoint) * Time.deltaTime);
            currentRotator = null;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = Vector3.zero;

        if (cameraTransform != null)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            move = (camForward * z + camRight * x).normalized;
        }
        else
        {
            move = new Vector3(x, 0f, z).normalized;
        }

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        controller.Move(move * speed * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                12f * Time.deltaTime
            );
        }

        if (controller.isGrounded)
        {
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
            jumpCount = 0;
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpCount++;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.3f)
        {
            RotatingObstacle rot = hit.collider.GetComponentInParent<RotatingObstacle>();
            if (rot != null)
            {
                currentRotator = rot;
                rotatorPoint = hit.point;
            }
        }

        if (hit.normal.y > 0.5f)
        {
            currentPlatform = hit.collider.GetComponentInParent<MovingVehiclePlatform>();
        }
    }

    public void Push(Vector3 force)
    {
        pushVelocity = force;
    }

    public void Bounce(float force)
    {
        velocity.y = Mathf.Sqrt(force * -2f * gravity);
    }

    void CheckFall()
    {
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
    }

    void HandleFire()
    {
        fireTimer -= Time.deltaTime;

        if ((Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0)) && fireTimer <= 0f)
        {
            fireTimer = fireCooldown;
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + transform.forward * 1f + Vector3.up * 1f;

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position);
        PlayerBullet pb = bullet.AddComponent<PlayerBullet>();
        pb.direction = AimDirection(spawnPos);
        pb.speed = playerBulletSpeed;
        pb.damage = bulletDamage;
        pb.lifeTime = bulletRange / playerBulletSpeed;
    }

    Vector3 AimDirection(Vector3 from)
    {
        EnemyTurret nearest = null;
        float best = bulletRange;

        foreach (EnemyTurret e in FindObjectsByType<EnemyTurret>(FindObjectsSortMode.None))
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < best)
            {
                best = d;
                nearest = e;
            }
        }

        if (nearest != null)
        {
            Collider col = nearest.GetComponentInChildren<Collider>();
            Vector3 target = col != null ? col.bounds.center : nearest.transform.position + Vector3.up;
            Vector3 toEnemy = (target - from).normalized;

            if (Vector3.Angle(transform.forward, toEnemy) < aimAngle)
            {
                return toEnemy;
            }
        }

        return transform.forward;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            health = 0;
            GameManager.instance.GameOver();
        }
    }

    void Respawn()
    {
        controller.enabled = false;
        transform.position = startPosition;
        controller.enabled = true;

        velocity = Vector3.zero;
        jumpCount = 0;
        health = maxHealth;
    }

    void OnGUI()
    {
        float barWidth = 250f;
        float barX = (Screen.width - barWidth) / 2f;

        DrawBar(new Rect(barX, 20, barWidth, 24), (float)health / maxHealth, Color.green);
        GUI.Label(new Rect(barX + 5, 20, barWidth, 24), "Can: " + health);
    }

    public static void DrawBar(Rect rect, float ratio, Color color)
    {
        ratio = Mathf.Clamp01(ratio);

        GUI.color = Color.black;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);

        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x + 2, rect.y + 2, (rect.width - 4) * ratio, rect.height - 4), Texture2D.whiteTexture);

        GUI.color = Color.white;
    }
}

public class PlayerBullet : MonoBehaviour
{
    public Vector3 direction;
    public float speed = 15f;
    public int damage = 10;
    public float lifeTime = 5f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;

        Debug.Log("Oyuncu mermisi carpti: " + other.name);

        EnemyTurret enemy = other.GetComponentInParent<EnemyTurret>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}