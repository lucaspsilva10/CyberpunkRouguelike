using UnityEngine;

public class DamageOverTime : MonoBehaviour
{
    private EnemyHealth enemyHealth;

    private int damagePerTick;
    private float tickInterval;
    private float duration;

    private float tickTimer;
    private float durationTimer;

    private bool isActive;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void Update()
    {
        if (!isActive)
            return;

        durationTimer -= Time.deltaTime;
        tickTimer -= Time.deltaTime;

        if (tickTimer <= 0f)
        {
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damagePerTick);
            }

            tickTimer = tickInterval;
        }

        if (durationTimer <= 0f)
        {
            isActive = false;
        }
    }

    public void ApplyBurn(int damage, float durationValue, float intervalValue)
    {
        damagePerTick = damage;
        duration = durationValue;
        tickInterval = intervalValue;

        durationTimer = duration;
        tickTimer = tickInterval;

        isActive = true;
    }
}