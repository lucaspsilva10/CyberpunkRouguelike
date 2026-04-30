using UnityEngine;

public class EnemyDeathDrop : MonoBehaviour
{
    [Header("XP Drop")]
    [SerializeField] private GameObject xpOrbPrefab;

    [Header("Health Drop")]
    [SerializeField] private GameObject healthOrbPrefab;
    [SerializeField] private float healthDropChance = 0.15f;

    public void DropXP()
    {
        if (xpOrbPrefab != null)
        {
            Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
        }

        TryDropHealth();
    }

    private void TryDropHealth()
    {
        if (healthOrbPrefab == null)
            return;

        float roll = Random.value;

        if (roll <= healthDropChance)
        {
            Vector3 offset = new Vector3(0.3f, 0f, 0f);
            Instantiate(healthOrbPrefab, transform.position + offset, Quaternion.identity);
        }
    }
}