using UnityEngine;

public class PlayerAutoRepair : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;

    private int healAmount = 0;
    private float healInterval = 2f;
    private float timer;

    private void Update()
    {
        if (healAmount <= 0)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            playerHealth.Heal(healAmount);
            timer = healInterval;
        }
    }

    public void SetAutoRepair(int amount, float interval)
    {
        healAmount = amount;
        healInterval = interval;
        timer = healInterval;
    }
}