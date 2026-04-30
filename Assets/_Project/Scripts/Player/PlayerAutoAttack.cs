using UnityEngine;

public class PlayerAutoAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Base Attack Stats")]
    [SerializeField] private float baseAttackInterval = 1f;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private int baseProjectileDamage = 1;

    [Header("Spread Settings")]
    [SerializeField] private float spreadAngle = 15f;

    private float attackTimer;

    private int bonusDamage = 0;
    private float bonusAttackRate = 0f;
    private int bonusProjectiles = 0;
    private int bonusPierce = 0;
    private int bonusBurnDamage = 0;
    private float burnDuration = 3f;
    private float burnTickInterval = 1f;
    private int bonusChain = 0;
    private float chainRange = 4f;

    private int permanentDamageBonus = 0;
    private float permanentAttackRateBonus = 0f;

    public int CurrentDamage => baseProjectileDamage + bonusDamage + permanentDamageBonus;
    public float CurrentAttackInterval => Mathf.Max(0.1f, baseAttackInterval - bonusAttackRate - permanentAttackRateBonus);
    public int TotalProjectiles => 1 + bonusProjectiles;

    private void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Fire();
            attackTimer = CurrentAttackInterval;
        }
    }

    private void Fire()
    {
        if (projectilePrefab == null || firePoint == null || playerMovement == null)
            return;

        Vector2 mainDirection = playerMovement.LastMoveDirection;

        if (TotalProjectiles <= 1)
        {
            SpawnProjectile(mainDirection);
            return;
        }

        float totalSpread = spreadAngle * (TotalProjectiles - 1);
        float startAngle = -totalSpread / 2f;

        for (int i = 0; i < TotalProjectiles; i++)
        {
            float angle = startAngle + spreadAngle * i;
            Vector2 direction = RotateVector(mainDirection, angle);
            SpawnProjectile(direction);
        }
    }

    private void SpawnProjectile(Vector2 direction)
    {
        GameObject projectileObj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        

        Projectile projectile = projectileObj.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                projectileSpeed,
                CurrentDamage,
                bonusPierce,
                bonusBurnDamage,
                burnDuration,
                burnTickInterval,
                bonusChain,
                chainRange
            );
        }
    }

    private Vector2 RotateVector(Vector2 vector, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        ).normalized;
    }

    public void SetBonusDamage(int value)
    {
        bonusDamage = value;
    }

    public void SetBonusAttackRate(float value)
    {
        bonusAttackRate = value;
    }

    public void SetBonusProjectiles(int value)
    {
        bonusProjectiles = value;
    }

    public void SetPermanentDamageBonus(int value)
    {
        permanentDamageBonus = value;
    }

    public void SetPermanentAttackRateBonus(float value)
    {
        permanentAttackRateBonus = value;
    }

    public void SetBaseDamage(int value)
    {
        baseProjectileDamage = value;
    }

    public void SetBaseAttackInterval(float value)
    {
        baseAttackInterval = value;
    }

    public void SetBonusPierce(int value)
    {
        bonusPierce = value;
    }
    public void SetBonusBurnDamage(int value)
    {
        bonusBurnDamage = value;
    }
    public void SetBonusChain(int value)
    {
        bonusChain = value;
    }
}