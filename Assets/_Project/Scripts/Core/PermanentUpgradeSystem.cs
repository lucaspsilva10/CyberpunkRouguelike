using System.Collections.Generic;
using UnityEngine;

public class PermanentUpgradeSystem : MonoBehaviour
{
    [Header("Available Upgrades")]
    [SerializeField] private List<PermanentUpgradeData> allUpgrades = new List<PermanentUpgradeData>();

    [Header("Chosen Upgrades")]
    [SerializeField] private List<PermanentUpgradeData> chosenUpgrades = new List<PermanentUpgradeData>();

    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAutoAttack playerAutoAttack;

    public List<PermanentUpgradeData> ChosenUpgrades => chosenUpgrades;

    private void Start()
    {
        LoadUpgradesFromRunManager();
        ApplyAllUpgrades();
    }

    public List<PermanentUpgradeData> GenerateChoices(int amount)
    {
        List<PermanentUpgradeData> choices = new List<PermanentUpgradeData>(allUpgrades);
        Shuffle(choices);

        if (choices.Count > amount)
        {
            choices.RemoveRange(amount, choices.Count - amount);
        }

        return choices;
    }

    public void PickUpgrade(PermanentUpgradeData upgrade)
    {
        if (upgrade == null)
            return;

        chosenUpgrades.Add(upgrade);

        if (RunManager.Instance != null)
        {
            RunManager.Instance.AddPermanentUpgrade(upgrade);
        }

        ApplyAllUpgrades();

        Debug.Log("Upgrade permanente escolhido: " + upgrade.upgradeName);
    }

    private void LoadUpgradesFromRunManager()
    {
        chosenUpgrades.Clear();

        if (RunManager.Instance == null)
            return;

        foreach (PermanentUpgradeData upgrade in RunManager.Instance.ChosenPermanentUpgrades)
        {
            chosenUpgrades.Add(upgrade);
        }
    }

    private void ApplyAllUpgrades()
    {
        float moveSpeedBonus = 0f;
        int damageBonus = 0;
        float fireRateBonus = 0f;

        foreach (PermanentUpgradeData upgrade in chosenUpgrades)
        {
            if (upgrade == null)
                continue;

            switch (upgrade.effectType)
            {
                case PermanentUpgradeEffectType.BaseDamageFlat:
                    damageBonus += Mathf.RoundToInt(upgrade.value);
                    break;

                case PermanentUpgradeEffectType.MoveSpeedFlat:
                    moveSpeedBonus += upgrade.value;
                    break;

                case PermanentUpgradeEffectType.FireRateFlat:
                    fireRateBonus += upgrade.value;
                    break;
            }
        }

        if (playerMovement != null)
            playerMovement.SetPermanentMoveSpeedBonus(moveSpeedBonus);

        if (playerAutoAttack != null)
        {
            playerAutoAttack.SetPermanentDamageBonus(damageBonus);
            playerAutoAttack.SetPermanentAttackRateBonus(fireRateBonus);
        }

        Debug.Log("Upgrades permanentes reaplicados.");
    }

    private void Shuffle(List<PermanentUpgradeData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            PermanentUpgradeData temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}