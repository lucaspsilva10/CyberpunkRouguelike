using System.Collections.Generic;
using UnityEngine;

public class ChipSystem : MonoBehaviour
{
    [Header("Available Chips")]
    [SerializeField] private List<ChipData> allChips = new List<ChipData>();

    [Header("Equipped Chips")]
    [SerializeField] private List<ChipInstance> equippedChips = new List<ChipInstance>();

    [Header("Rules")]
    [SerializeField] private int maxChipSlots = 6;

    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAutoAttack playerAutoAttack;
    [SerializeField] private PlayerAutoRepair playerAutoRepair;
    [SerializeField] private PickupMagnet pickupMagnet;

    public List<ChipInstance> EquippedChips => equippedChips;

    private void Start()
    {
        ReapplyAllEffects();
    }

    public List<ChipData> GenerateLevelUpChoices(int amount)
    {
        List<ChipData> validChoices = new List<ChipData>();

        foreach (ChipData chip in allChips)
        {
            if (chip == null)
                continue;

            ChipInstance existing = GetEquippedChip(chip);

            if (existing != null)
            {
                if (existing.level < chip.maxLevel)
                {
                    validChoices.Add(chip);
                }
            }
            else
            {
                if (equippedChips.Count < maxChipSlots)
                {
                    validChoices.Add(chip);
                }
            }
        }

        Shuffle(validChoices);

        if (validChoices.Count > amount)
        {
            validChoices.RemoveRange(amount, validChoices.Count - amount);
        }

        return validChoices;
    }

    public void PickChip(ChipData chipData)
    {
        if (chipData == null)
            return;

        ChipInstance existing = GetEquippedChip(chipData);

        if (existing != null)
        {
            existing.LevelUp();
            Debug.Log("Chip evoluído: " + chipData.chipName + " -> nível " + existing.level);
        }
        else
        {
            if (equippedChips.Count >= maxChipSlots)
            {
                Debug.Log("Sem slots disponíveis para novo chip.");
                return;
            }

            ChipInstance newChip = new ChipInstance(chipData);
            equippedChips.Add(newChip);
            Debug.Log("Novo chip equipado: " + chipData.chipName);
        }

        ReapplyAllEffects();
    }

    private ChipInstance GetEquippedChip(ChipData chipData)
    {
        foreach (ChipInstance chip in equippedChips)
        {
            if (chip.data == chipData)
                return chip;
        }

        return null;
    }

    public void ReapplyAllEffects()
    {
        float totalMoveSpeed = 0f;
        int totalDamage = 0;
        float totalAttackRate = 0f;
        int autoRepairAmount = 0;
        int totalBonusProjectiles = 0;
        int totalPierce = 0;
        float totalMagnetRange = 0f;
        int totalBurnDamage = 0;
        int totalChain = 0;

        foreach (ChipInstance chip in equippedChips)
        {
            if (chip == null || chip.data == null)
                continue;

            float value = chip.data.GetValueForLevel(chip.level);

            switch (chip.data.effectType)
            {
                case ChipEffectType.DamageFlat:
                    totalDamage += Mathf.RoundToInt(value);
                    break;

                case ChipEffectType.MoveSpeedFlat:
                    totalMoveSpeed += value;
                    break;

                case ChipEffectType.AttackRateFlat:
                    totalAttackRate += value;
                    break;

                case ChipEffectType.AutoRepair:
                    autoRepairAmount += Mathf.RoundToInt(value);
                    break;

                case ChipEffectType.SpreadShot:
                    totalBonusProjectiles += Mathf.RoundToInt(value);
                    break;

                case ChipEffectType.Pierce:
                    totalPierce += Mathf.RoundToInt(value);
                    break;

                case ChipEffectType.MagnetRange:
                    totalMagnetRange += value;
                    break;

                case ChipEffectType.PlasmaBurn:
                    totalBurnDamage += Mathf.RoundToInt(value);
                    break;
                
                case ChipEffectType.Chain:
                    totalChain += Mathf.RoundToInt(value);
                    break;
            }
        }

        if (playerMovement != null)
        {
            playerMovement.SetBonusMoveSpeed(totalMoveSpeed);
        }

        if (playerAutoAttack != null)
        {
            playerAutoAttack.SetBonusDamage(totalDamage);
            playerAutoAttack.SetBonusAttackRate(totalAttackRate);
            playerAutoAttack.SetBonusProjectiles(totalBonusProjectiles);
            playerAutoAttack.SetBonusPierce(totalPierce);
            playerAutoAttack.SetBonusBurnDamage(totalBurnDamage);
        }
        if (playerAutoRepair != null)
        {
            playerAutoRepair.SetAutoRepair(autoRepairAmount, 2f);
        }

        if (pickupMagnet != null)
        {
            pickupMagnet.SetBonusMagnetRange(totalMagnetRange);
        }

        Debug.Log($"Stats reaplicados | Dano +{totalDamage} | Move +{totalMoveSpeed} | AttackRate +{totalAttackRate}");
    }

    public void ResetChips()
    {
        equippedChips.Clear();
        ReapplyAllEffects();
        Debug.Log("Chips resetados no fim da fase.");
    }

    private void Shuffle(List<ChipData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            ChipData temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

}