using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Button optionButton1;
    [SerializeField] private Button optionButton2;
    [SerializeField] private Button optionButton3;

    [SerializeField] private TextMeshProUGUI optionText1;
    [SerializeField] private TextMeshProUGUI optionText2;
    [SerializeField] private TextMeshProUGUI optionText3;

    [Header("References")]
    [SerializeField] private ChipSystem chipSystem;

    private List<ChipData> currentChoices = new List<ChipData>();

    private void Start()
    {
        panel.SetActive(false);

        optionButton1.onClick.AddListener(() => ChooseOption(0));
        optionButton2.onClick.AddListener(() => ChooseOption(1));
        optionButton3.onClick.AddListener(() => ChooseOption(2));
    }

    public void ShowLevelUp()
    {
        if (chipSystem == null)
            return;

        currentChoices = chipSystem.GenerateLevelUpChoices(3);

        panel.SetActive(true);
        Time.timeScale = 0f;

        SetupButton(optionButton1, optionText1, 0);
        SetupButton(optionButton2, optionText2, 1);
        SetupButton(optionButton3, optionText3, 2);
    }

    private void SetupButton(Button button, TextMeshProUGUI label, int index)
    {
        if (index < currentChoices.Count && currentChoices[index] != null)
        {
            ChipData chip = currentChoices[index];
            label.text = chip.chipName + "\n" + chip.description;
            button.gameObject.SetActive(true);
        }
        else
        {
            button.gameObject.SetActive(false);
        }
    }

    private void ChooseOption(int index)
    {
        if (index < 0 || index >= currentChoices.Count)
            return;

        ChipData selectedChip = currentChoices[index];
        chipSystem.PickChip(selectedChip);

        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}