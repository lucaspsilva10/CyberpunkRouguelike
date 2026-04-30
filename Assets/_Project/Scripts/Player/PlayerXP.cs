using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    [Header("XP")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int xpToNextLevel = 5;

    [Header("UI")]
    [SerializeField] private LevelUpUI levelUpUI;

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;
    public int XPToNextLevel => xpToNextLevel;

    public void AddXP(int amount)
    {
        currentXP += amount;
        //Debug.Log("XP atual: " + currentXP + "/" + xpToNextLevel);

        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        xpToNextLevel += 3;

        //Debug.Log("Subiu para o nível " + currentLevel);

        if (levelUpUI != null)
        {
            levelUpUI.ShowLevelUp();
        }
    }

    public void ResetPhaseXP()
    {
        currentLevel = 1;
        currentXP = 0;
        xpToNextLevel = 5;
    }
}