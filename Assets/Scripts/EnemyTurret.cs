using UnityEngine;
using System.Collections;

public class EnemyTurret : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 1.5f;
    public float range = 10f;

    public int bulletDamage = 5;
    public int maxHealth = 60;
    public float barHeight = 2.5f;
    public Transform body;
    public float hitStunTime = 0.5f;
    public float deathDelay = 2f;
    public Vector3 bulletRotationOffset = new Vector3(90f, 0f, 0f);

    int health;
    Transform player;
    float timer;
    Animator animator;
    EnemyMovement movement;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        health = maxHealth;
        if (body == null) body = transform;
        animator = GetComponentInChildren<Animator>();
        movement = GetComponent<EnemyMovement>();
    }

    public void TakeDamage(int amount)
    {
        if (health <= 0) return;
        health -= amount;
        if (health <= 0)
        {
            if (movement != null) movement.enabled = false;
            if (animator != null) animator.CrossFadeInFixedTime("Death", 0.1f);
            enabled = false;
            Destroy(gameObject, deathDelay);
        }
        else
        {
            StartCoroutine(HitReact());
        }
    }

    IEnumerator HitReact()
    {
        if (movement != null) movement.enabled = false;
        if (animator != null) animator.CrossFadeInFixedTime("HitReact", 0.1f);
        yield return new WaitForSeconds(hitStunTime);
        if (movement != null && health > 0) movement.enabled = true;
    }

    void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(body.position + Vector3.up * barHeight);
        if (screenPos.z < 0) return;

        float width = 80f;
        Rect rect = new Rect(screenPos.x - width / 2f, Screen.height - screenPos.y, width, 10f);
        PlayerMovement.DrawBar(rect, (float)health / maxHealth, Color.red);
    }

    void Update()
    {
        if (Vector3.Distance(body.position, player.position) > range) return;

        timer += Time.deltaTime;
        if (timer >= fireRate)
        {
            timer = 0;
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, body.position, Quaternion.identity);
        Vector3 direction = (player.position - body.position).normalized;
        bullet.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(bulletRotationOffset);
        EnemyBullet eb = bullet.AddComponent<EnemyBullet>();
        eb.direction = direction;
        eb.damage = bulletDamage;
    }
}

public class EnemyBullet : MonoBehaviour
{
    public Vector3 direction;
    public float speed = 8f;
    public int damage = 10;

    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other) { Hit(other.gameObject); }
    void OnTriggerEnter(Collider other) { Hit(other.gameObject); }

    void Hit(GameObject other)
    {
        if (other.CompareTag("Player"))
        {
            other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}