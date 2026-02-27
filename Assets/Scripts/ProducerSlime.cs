using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ProducerSlime : MonoBehaviour
{
    [Header("데이터")]
    public ProducerSlimeData data;

    [Header("UI")]
    public Text titleText;         // 예: "Lv.1 코인 슬라임"
    public Text infoText;          // 예: "60초마다 10코인을 생산합니다.\n(업그레이드 시 +10%)"
    public Text storedText;
    public GameObject buy; // Unlock
    public GameObject upgrade; // Upgrade
    public Button buyButton;       // Unlock 버튼
    public Button upgradeButton;   // Upgrade 버튼
    public Button collectButton;
    public Text buyButtonText;
    public Text upgradeButtonText;
    public Text costText;
    public Text collectButtonText;

    private PlayerStats player;
    private float productionTimer = 0f;
    private readonly float productionInterval = 60f; // 60초마다 생산

    private string lastSaveKey => $"{data.slimeName}_LastTime";
    private string storedKey => $"{data.slimeName}_Stored";

    void Start()
    {
        player = FindObjectOfType<PlayerStats>();
        LoadOfflineProduction();

        if (ProductionManager.Instance != null)
            ProductionManager.Instance.Register(this);

        buyButton.onClick.AddListener(BuySlime);
        upgradeButton.onClick.AddListener(UpgradeSlime);
        collectButton.onClick.AddListener(Collect);

        UpdateUI();
    }

    void Update()
    {
        if (!data.isPurchased) return;

        productionTimer += Time.deltaTime;
        if (productionTimer >= productionInterval)
        {
            ProduceResource();
            productionTimer = 0f;
        }
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveProductionState();
    }

    void OnApplicationQuit()
    {
        SaveProductionState();
    }

    void ProduceResource()
    {
        float produced = GetProductionAmount();
        data.storedAmount += produced;
    }
    
    public void Collect()
    {
        if (data.storedAmount <= 0)
        {
            Debug.Log("수확할 생산품이 없습니다!");
            return;
        }

        int reward = Mathf.FloorToInt(data.storedAmount);

        switch (data.productionType)
        {
            case ProducerSlimeData.ProductionType.Coin:
                player.AddCoin(reward);
                break;
            case ProducerSlimeData.ProductionType.Pixel:
                player.AddPixel(reward);
                break;
            case ProducerSlimeData.ProductionType.Exp:
                player.AddExp(reward);
                break;
        }

        Debug.Log($"{data.slimeName} 수확 완료: {reward} {data.productionType}");

        data.storedAmount = 0;
        UpdateStoredUI();
        SaveProductionState();
        
        if (ProductionManager.Instance != null)
            ProductionManager.Instance.UpdateTotalStoredText();
    }

    // 구매 처리
    void BuySlime()
    {
        if (data.isPurchased) return;
        if (player.coin < data.baseCost)
        {
            Debug.Log("코인이 부족합니다!");
            return;
        }

        player.coin -= data.baseCost;
        data.isPurchased = true;
        buyButton.interactable = false;
        buyButtonText.text = "보유 중";
        upgradeButton.interactable = true;
        collectButton.interactable = true;

        SaveProductionState();
        UpdateUI();

        Debug.Log($"{data.slimeName} 구매 완료!");
    }

    // 업그레이드 처리
    void UpgradeSlime()
    {
        if (!data.isPurchased) return;
        if (data.level >= data.maxLevel)
        {
            Debug.Log("이미 최대 레벨입니다!");
            return;
        }

        int cost = Mathf.RoundToInt(data.level * data.upgradeCostMultiplier);
        if (player.pixel < cost)
        {
            Debug.Log("픽셀이 부족합니다!");
            return;
        }

        player.pixel -= cost;
        data.level++;
        UpdateUI();
        SaveProductionState();

        Debug.Log($"{data.slimeName} 업그레이드! 현재 레벨: {data.level}");
    }

    // 현재 생산량 계산
    float GetProductionAmount()
    {
        return data.baseProductionAmount * Mathf.Pow(1 + data.productionGrowthPercent / 100f, data.level - 1);
    }

    // UI 업데이트
    void UpdateUI()
    {
        string resourceName = data.productionType == ProducerSlimeData.ProductionType.Coin ? "코인" :
                              data.productionType == ProducerSlimeData.ProductionType.Pixel ? "픽셀" : "경험치";

        // 생산량 계산
        float amount = GetProductionAmount();

        // 첫 줄: 레벨 & 이름
        titleText.text = data.isPurchased
            ? $"Lv.{data.level} {data.slimeName}"
            : $"{data.slimeName} (잠김)";

        // 둘째 줄: 생산 정보
        if (resourceName != "경험치")
            infoText.text = $"{productionInterval:F0}초마다 {amount:F0}{resourceName}을 생산\n" +
                            $"(업그레이드 시 +{data.productionGrowthPercent}%)";
        else
            infoText.text = $"{productionInterval:F0}초마다 {amount:F0}{resourceName}를 생산\n" +
                            $"(업그레이드 시 +{data.productionGrowthPercent}%)";

        UpdateStoredUI();
        
        // 버튼 상태
        if (!data.isPurchased)
        {
            buyButton.interactable = true;
            buyButtonText.text = "구매";
            buy.SetActive(true);
            upgradeButton.interactable = false;
            upgrade.SetActive(false);
            upgradeButtonText.text = "레벨업";
            costText.text = $"{data.baseCost} 코인";
        }
        else
        {
            buyButton.interactable = false;
            buy.SetActive(false);
            upgrade.SetActive(true);

            if (data.level >= data.maxLevel)
            {
                upgradeButton.interactable = false;
                upgradeButtonText.text = "Max";
                costText.text = "Max";
            }
            else
            {
                upgradeButton.interactable = true;
                int upgradeCost = Mathf.RoundToInt(data.level * data.upgradeCostMultiplier);
                upgradeButtonText.text = "레벨업";
                costText.text = $"{upgradeCost} 픽셀";
            }
        }
    }
    
    void UpdateStoredUI()
    {
        string resourceName = data.productionType == ProducerSlimeData.ProductionType.Coin ? "코인" :
            data.productionType == ProducerSlimeData.ProductionType.Pixel ? "픽셀" : "경험치";

        storedText.text = $"저장된 생산량: {data.storedAmount:F0} {resourceName}";
        collectButtonText.text = "생산품 받기";
    }
    
    void LoadOfflineProduction()
    {
        if (!PlayerPrefs.HasKey(lastSaveKey)) return;

        double lastTime = Convert.ToDouble(PlayerPrefs.GetString(lastSaveKey));
        double elapsedSeconds = (DateTime.Now - DateTime.FromBinary((long)lastTime)).TotalSeconds;

        if (elapsedSeconds > 0)
        {
            float produced = (float)(elapsedSeconds / productionInterval) * GetProductionAmount();
            data.storedAmount += produced;
            Debug.Log($"{data.slimeName} 오프라인 생산량: {produced:F1}");
        }

        data.storedAmount = PlayerPrefs.GetFloat(storedKey, data.storedAmount);
    }
    
    void SaveProductionState()
    {
        PlayerPrefs.SetString(lastSaveKey, DateTime.Now.ToBinary().ToString());
        PlayerPrefs.SetFloat(storedKey, data.storedAmount);
        PlayerPrefs.Save();
    }
}
