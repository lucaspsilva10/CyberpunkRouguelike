using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;

    [Header("Characters")]
    [SerializeField] private CharacterData character1;
    [SerializeField] private CharacterData character2;
    [SerializeField] private CharacterData character3;

    [Header("Buttons")]
    [SerializeField] private Button button1;
    [SerializeField] private Button button2;
    [SerializeField] private Button button3;

    [Header("Button Texts")]
    [SerializeField] private TextMeshProUGUI text1;
    [SerializeField] private TextMeshProUGUI text2;
    [SerializeField] private TextMeshProUGUI text3;

    private void Start()
    {
        if (RunManager.Instance != null && RunManager.Instance.SelectedCharacter != null)
        {
            panel.SetActive(false);
            return;
        }

        Time.timeScale = 0f;

        SetupButton(button1, text1, character1);
        SetupButton(button2, text2, character2);
        SetupButton(button3, text3, character3);
    }

    private void SetupButton(Button button, TextMeshProUGUI text, CharacterData character)
    {
        if (character == null)
            return;

        text.text = character.characterName + "\n" + character.description;

        button.onClick.AddListener(() =>
        {
            ChooseCharacter(character);
        });
    }

    private void ChooseCharacter(CharacterData character)
    {
        if (RunManager.Instance != null)
        {
            RunManager.Instance.SelectCharacter(character);
        }

        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}