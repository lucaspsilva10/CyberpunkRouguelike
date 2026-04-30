using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int currentHP;

    private bool isDead = false;

    public int MaxHP => maxHP;
    public int CurrentHP => currentHP;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHP = maxHP;
    }

    public void SetMaxHP(int value)
    {
        maxHP = value;
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        Debug.Log("Player tomou dano. HP: " + currentHP + "/" + maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        StageManager stageManager = FindAnyObjectByType<StageManager>();

        if (stageManager != null)
        {
            stageManager.OnPlayerDied();
        }

        Debug.Log("Player morreu.");
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        currentHP += amount;
        currentHP = Mathf.Min(currentHP, maxHP);

        Debug.Log("Player curou. HP: " + currentHP + "/" + maxHP);
    }
}