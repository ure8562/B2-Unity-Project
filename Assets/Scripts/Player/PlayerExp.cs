using UnityEngine;
using UnityEngine.UI;

public class PlayerExp : MonoBehaviour
{
    public static PlayerExp Instance { get; private set; }

    [Header("UI")]
    public Slider expBar;
    public GameObject levelUpPanel;

    [Header("Stats")]
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 50; // 1레벨 기준 필요 경험치
    public float growthRate = 1.5f; // 레벨업마다 필요 경험치 증가 비율

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateExpBar();
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
    }

    public void GainExp(int amount)
    {
        currentExp += amount;

        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }

        UpdateExpBar();
    }

    void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * growthRate);

        // 게임 일시정지
        Time.timeScale = 0f;

        // 레벨업 패널 표시
        if (levelUpPanel != null)
            levelUpPanel.SetActive(true);

        Debug.Log($"레벨업! 현재 레벨: {level}");
    }

    public void OnUpgradeSelected(string type)
    {
        // 강화 적용
        switch (type)
        {
            case "Attack": PlayerStats.Instance.attackPower *= 1.1f; break;
            case "Speed": PlayerStats.Instance.attackSpeed *= 1.1f; break;
            case "Move": PlayerStats.Instance.moveSpeed *= 1.1f; break;
        }

        // 패널 닫기
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void UpdateExpBar()
    {
        if (expBar != null)
        {
            expBar.maxValue = expToNextLevel;
            expBar.value = currentExp;
        }
    }
}
