using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private int damage;
    private int pierceCount;

    private int burnDamage;
    private float burnDuration;
    private float burnTickInterval;

    private int chainCount;
    private float chainRange;

    [SerializeField] private float lifetime = 3f;

    public void Initialize(
        Vector2 dir,
        float moveSpeed,
        int damageAmount,
        int pierceAmount = 0,
        int burnDamageAmount = 0,
        float burnDurationAmount = 0f,
        float burnTickIntervalAmount = 1f,
        int chainAmount = 0,
        float chainRangeAmount = 4f
    )
    {
        direction = dir.normalized;
        speed = moveSpeed;
        damage = damageAmount;
        pierceCount = pierceAmount;

        burnDamage = burnDamageAmount;
        burnDuration = burnDurationAmount;
        burnTickInterval = burnTickIntervalAmount;

        chainCount = chainAmount;
        chainRange = chainRangeAmount;

        RotateToDirection();
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();

        if (enemy == null)
            return;

        enemy.TakeDamage(damage);
        ApplyBurn(other);

        if (chainCount > 0)
        {
            EnemyHealth nextEnemy = FindNearestEnemy(other.transform);

            if (nextEnemy != null)
            {
                chainCount--;

                direction = ((Vector2)nextEnemy.transform.position - (Vector2)transform.position).normalized;
                RotateToDirection();

                return;
            }
        }

        if (pierceCount > 0)
        {
            pierceCount--;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void ApplyBurn(Collider2D other)
    {
        if (burnDamage <= 0)
            return;

        DamageOverTime dot = other.GetComponent<DamageOverTime>();

        if (dot != null)
        {
            dot.ApplyBurn(burnDamage, burnDuration, burnTickInterval);
        }
    }

    private EnemyHealth FindNearestEnemy(Transform enemyAlreadyHit)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, chainRange);

        EnemyHealth nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();

            if (enemy == null)
                continue;

            if (hit.transform == enemyAlreadyHit)
                continue;

            float distance = Vector2.Distance(transform.position, hit.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void RotateToDirection()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}