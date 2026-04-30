using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Run Data")]
    [SerializeField] private int currentAct = 1;
    [SerializeField] private int currentStageInAct = 1;
    [SerializeField] private int money = 0;

    [Header("Rules")]
    [SerializeField] private int stagesPerAct = 8;
    [SerializeField] private int maxActs = 3;

    [Header("State")]
    [SerializeField] private bool bossPending = false;
    [SerializeField] private bool runComplete = false;

    [Header("Permanent Upgrades")]
    [SerializeField] private List<PermanentUpgradeData> chosenPermanentUpgrades = new List<PermanentUpgradeData>();

    [SerializeField] private CharacterData selectedCharacter;
    public int CurrentAct => currentAct;
    public int CurrentStageInAct => currentStageInAct;
    public int Money => money;
    public bool IsBossStage => bossPending;
    public bool IsRunComplete => runComplete;
    public List<PermanentUpgradeData> ChosenPermanentUpgrades => chosenPermanentUpgrades;
    public CharacterData SelectedCharacter => selectedCharacter;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void CompleteNormalStage(int moneyReward)
    {
        money += moneyReward;

        if (currentStageInAct >= stagesPerAct)
        {
            bossPending = true;
            Debug.Log("Boss liberado!");
        }
        else
        {
            currentStageInAct++;
        }

        Debug.Log("Dinheiro atual: " + money);
    }

    public void CompleteBoss()
    {
        bossPending = false;

        if (currentAct >= maxActs)
        {
            runComplete = true;
            Debug.Log("Run completa!");
            return;
        }

        currentAct++;
        currentStageInAct = 1;

        Debug.Log("Avançou para o Ato " + currentAct);
    }

    public void AddPermanentUpgrade(PermanentUpgradeData upgrade)
    {
        if (upgrade == null)
            return;

        chosenPermanentUpgrades.Add(upgrade);
    }

    public void ResetRun()
    {
        currentAct = 1;
        currentStageInAct = 1;
        money = 0;
        bossPending = false;
        runComplete = false;
        chosenPermanentUpgrades.Clear();
        selectedCharacter = null;
    }

    public void SelectCharacter(CharacterData character)
    {
        selectedCharacter = character;
        Debug.Log("Personagem escolhido: " + character.characterName);
    }
}