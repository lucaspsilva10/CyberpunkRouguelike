using System.Text;
using TMPro;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI xpText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI chipsText;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("References")]
    [SerializeField] private PlayerXP playerXP;
    [SerializeField] private ChipSystem chipSystem;
    [SerializeField] private StageManager stageManager;
    [SerializeField] private PlayerHealth playerHealth;

    private void Update()
    {
        if (playerHealth != null)
        {
            hpText.text = "HP: " + playerHealth.CurrentHP + " / " + playerHealth.MaxHP;
        }

        if (playerXP != null)
        {
            levelText.text = "Level: " + playerXP.CurrentLevel;
            xpText.text = "XP: " + playerXP.CurrentXP + " / " + playerXP.XPToNextLevel;
        }

        if (stageManager != null)
        {
            timerText.text = "Time: " + Mathf.CeilToInt(stageManager.RemainingTime);
        }

        if (RunManager.Instance != null)
        {
            if (RunManager.Instance.IsBossStage)
            {
                stageText.text = "Ato " + RunManager.Instance.CurrentAct + " - Boss";
            }
            else
            {
                stageText.text = "Ato " + RunManager.Instance.CurrentAct + " - Fase " + RunManager.Instance.CurrentStageInAct;
            }

            moneyText.text = "Dinheiro: " + RunManager.Instance.Money;
        }

        if (chipSystem != null)
        {
            UpdateChipsText();
        }
    }

    private void UpdateChipsText()
    {
        if (chipSystem.EquippedChips.Count == 0)
        {
            chipsText.text = "Chips:\n- Nenhum";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Chips:");

        foreach (ChipInstance chip in chipSystem.EquippedChips)
        {
            if (chip != null && chip.data != null)
            {
                sb.AppendLine("- " + chip.data.chipName + " Lv." + chip.level);
            }
        }

        chipsText.text = sb.ToString();
    }
}