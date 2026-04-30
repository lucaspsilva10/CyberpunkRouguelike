using UnityEngine;

public class PlayerCharacterLoader : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAutoAttack playerAutoAttack;
    [SerializeField] private PlayerHealth playerHealth;

    private void Start()
    {
        if (RunManager.Instance == null)
            return;

        CharacterData character = RunManager.Instance.SelectedCharacter;

        if (character == null)
            return;

        ApplyCharacter(character);
    }

    private void ApplyCharacter(CharacterData character)
    {
        if (playerMovement != null)
            playerMovement.SetBaseMoveSpeed(character.baseMoveSpeed);

        if (playerAutoAttack != null)
        {
            playerAutoAttack.SetBaseDamage(character.baseDamage);
            playerAutoAttack.SetBaseAttackInterval(character.baseAttackInterval);
        }

        if (playerHealth != null)
            playerHealth.SetMaxHP(character.baseMaxHP);

        Debug.Log("Stats aplicados: " + character.characterName);
    }
}