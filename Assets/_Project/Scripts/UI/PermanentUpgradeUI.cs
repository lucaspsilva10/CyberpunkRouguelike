using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PermanentUpgradeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PermanentUpgradeSystem upgradeSystem;

    [Header("Buttons")]
    [SerializeField] private Button button1;
    [SerializeField] private Button button2;
    [SerializeField] private Button button3;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI text1;
    [SerializeField] private TextMeshProUGUI text2;
    [SerializeField] private TextMeshProUGUI text3;

    private List<PermanentUpgradeData> currentChoices = new List<PermanentUpgradeData>();

    private void Start()
    {
        button1.onClick.AddListener(() => Pick(0));
        button2.onClick.AddListener(() => Pick(1));
        button3.onClick.AddListener(() => Pick(2));
    }

    public void ShowChoices()
    {
        currentChoices = upgradeSystem.GenerateChoices(3);

        SetupButton(button1, text1, 0);
        SetupButton(button2, text2, 1);
        SetupButton(button3, text3, 2);
    }

    private void SetupButton(Button button, TextMeshProUGUI text, int index)
    {
        if (index >= currentChoices.Count)
        {
            button.gameObject.SetActive(false);
            return;
        }

        PermanentUpgradeData upgrade = currentChoices[index];

        text.text = upgrade.upgradeName + "\n" + upgrade.description;
        button.gameObject.SetActive(true);
    }

    private void Pick(int index)
    {
        if (index < 0 || index >= currentChoices.Count)
            return;

        upgradeSystem.PickUpgrade(currentChoices[index]);

        button1.gameObject.SetActive(false);
        button2.gameObject.SetActive(false);
        button3.gameObject.SetActive(false);
    }
}