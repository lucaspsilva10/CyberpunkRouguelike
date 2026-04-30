using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private bool isBoss = false;

    private int currentHealth;
    private EnemyDeathDrop deathDrop;

    private void Awake()
    {
        currentHealth = maxHealth;
        deathDrop = GetComponent<EnemyDeathDrop>();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isBoss)
        {
            StageManager stageManager = FindAnyObjectByType<StageManager>();

            if (stageManager != null)
            {
                stageManager.OnBossDefeated();
            }
        }
        else
        {
            if (deathDrop != null)
            {
                deathDrop.DropXP();
            }
        }

        Destroy(gameObject);
    }
}