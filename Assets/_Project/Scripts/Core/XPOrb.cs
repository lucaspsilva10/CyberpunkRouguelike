using UnityEngine;

public class XPOrb : MonoBehaviour
{
    [SerializeField] private int xpValue = 1;

    public int XPValue => xpValue;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerXP playerXP = other.GetComponent<PlayerXP>();
        if (playerXP != null)
        {
            playerXP.AddXP(xpValue);
            Destroy(gameObject);
        }
    }
}