using UnityEngine;

public class PickupMagnet : MonoBehaviour
{
    [SerializeField] private float baseMagnetRange = 1.5f;
    [SerializeField] private float pullSpeed = 8f;

    private float bonusMagnetRange = 0f;

    public float CurrentMagnetRange => baseMagnetRange + bonusMagnetRange;

    public void SetBonusMagnetRange(float value)
    {
        bonusMagnetRange = value;
    }

    private void Update()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, CurrentMagnetRange);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent<PickupTarget>(out PickupTarget pickup))
            {
                pickup.MoveTowards(transform.position, pullSpeed);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, CurrentMagnetRange);
    }
}