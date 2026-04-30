using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StageManager : MonoBehaviour
{
    [Header("Stage Settings")]
    [SerializeField] private float stageDuration = 30f;
    [SerializeField] private int moneyReward = 25;

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerXP playerXP;
    [SerializeField] private ChipSystem chipSystem;
    [SerializeField] private GameObject stageCompletePanel;
    [SerializeField] private PermanentUpgradeUI permanentUpgradeUI;
    [SerializeField] private TextMeshProUGUI completeText;
    [SerializeField] private TextMeshProUGUI nextButtonText;
    [SerializeField] private GameObject gameOverPanel;

    private float remainingTime;
    private bool stageEnded = false;
    private bool isBossStage = false;

    public float RemainingTime => remainingTime;
    public bool StageEnded => stageEnded;
    public bool IsBossStage => isBossStage;

    private void Start()
    {
        remainingTime = stageDuration;

        if (stageCompletePanel != null)
            stageCompletePanel.SetActive(false);

        if (RunManager.Instance != null)
        {
            isBossStage = RunManager.Instance.IsBossStage;
        }

        if (isBossStage)
        {
            StartBossStage();
        }
        else
        {
            StartNormalStage();
        }
    }

    private void Update()
    {
        if (stageEnded)
            return;

        if (isBossStage)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            EndNormalStage();
        }
    }

    private void StartNormalStage()
    {
        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(true);

        Debug.Log("Fase normal iniciada.");
    }

    private void StartBossStage()
    {
        remainingTime = 0f;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(false);

        if (bossPrefab != null && bossSpawnPoint != null)
        {
            Instantiate(bossPrefab, bossSpawnPoint.position, Quaternion.identity);
        }

        Debug.Log("Boss iniciado.");
    }

    private void EndNormalStage()
    {
        if (stageEnded)
            return;

        stageEnded = true;
        remainingTime = 0f;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(false);

        ResetTemporaryProgress();

        if (RunManager.Instance != null)
            RunManager.Instance.CompleteNormalStage(moneyReward);

        if (stageCompletePanel != null)
            stageCompletePanel.SetActive(true);

        if (completeText != null)
            completeText.text = "FASE CONCLUÍDA!";

        if (nextButtonText != null)
        {
            if (RunManager.Instance != null && RunManager.Instance.IsBossStage)
                nextButtonText.text = "Ir para o Boss";
            else
                nextButtonText.text = "Próxima Fase";
        }

        if (permanentUpgradeUI != null)
            permanentUpgradeUI.ShowChoices();

        Time.timeScale = 0f;
    }

    public void OnBossDefeated()
    {
        if (stageEnded)
            return;

        stageEnded = true;

        ResetTemporaryProgress();

        if (RunManager.Instance != null)
            RunManager.Instance.CompleteBoss();

        if (stageCompletePanel != null)
            stageCompletePanel.SetActive(true);

        if (completeText != null)
            completeText.text = "BOSS DERROTADO!";

        if (nextButtonText != null)
        {
            if (RunManager.Instance != null && RunManager.Instance.IsRunComplete)
                nextButtonText.text = "Finalizar Run";
            else
                nextButtonText.text = "Próximo Ato";
        }

        Time.timeScale = 0f;
    }

    public void NextStage()
    {
        Time.timeScale = 1f;

        if (RunManager.Instance != null && RunManager.Instance.IsRunComplete)
        {
            RunManager.Instance.ResetRun();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ResetTemporaryProgress()
    {
        if (playerXP != null)
            playerXP.ResetPhaseXP();

        if (chipSystem != null)
            chipSystem.ResetChips();
    }

    public void OnPlayerDied()
    {
        if (stageEnded)
            return;

        stageEnded = true;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartRun()
    {
        Time.timeScale = 1f;

        if (RunManager.Instance != null)
        {
            RunManager.Instance.ResetRun();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}