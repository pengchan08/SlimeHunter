using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class BossManager : MonoBehaviour
{
    public static BossManager Instance;

    [Header("보스 데이터")]
    public BossData[] bosses;

    [Header("UI 요소")]
    public GameObject bossUIPanel;
    public GameObject mainUIPanel;
    public SpriteRenderer boss;
    public Text bossNameText;
    public Button retreatButton;
    public Button attackButton;
    public Text rewardText;
    
    private Coroutine bossTimerCoroutine;
    
    [Header("플레이어 공격 쿨다운")]
    public Slider attackCooldownSlider;

    [Header("기타 요소")]
    public Text atkText;
    public Text aspText;
    public Text critText;
    public Text critDmgText;
    public Text coinBonusText;
    public Text pixelBonusText;

    [Header("애니메이션 (애니메이터)")]
    public GameObject lose;
    private Animator loseAnim;
    
    public GameObject reWard;
    private Animator reWardAnim;

    private PlayerStats playerStats;
    private BossData currentBoss;

    private bool canAttack = true;
    
    [Header("데미지 텍스트")]
    public GameObject damageTextPrefab;
    public RectTransform damageTextContainer;
    public Vector3 damageTextWorldOffset = new Vector3(0f, 1.5f, 0f);
    
    private SlimeManager manager;
    public Animator bossAnimator;

    [Header("보스 입장 쿨타임")]
    public float bossCooldownDuration = 300f;
    private Dictionary<int, float> bossCooldownRemaining = new Dictionary<int, float>();
    private Dictionary<int, bool> bossCooldownActive = new Dictionary<int, bool>();

    public Text[] bossCooldownText;

    private int currentBossIndex = -1;

    [Header("보스 HP UI")]
    public Slider bossFrontHp;
    public Slider bossDelayHp;
    
    [Header("보스 제한시간 UI")]
    public Slider bossTimerSlider;
    
    private int currentShield = 0;
    private Coroutine shieldCoroutine;

    public Transform shieldPanel;
    public GameObject shieldIconPrefab;
    private List<GameObject> activeShields = new List<GameObject>();
    
    private float originalCritChance;
    
    private Coroutine demonSkillCoroutine;
    private bool critReduced = false;

    public Image debuffOverlay;
    
    private bool atkReduced = false;
    private float originalAtkPower;
    private Coroutine kingSkillCoroutine;
    
    private void Awake()
    {
        Instance = this;

        playerStats = FindObjectOfType<PlayerStats>();
        UpdateUI();

        loseAnim = lose.GetComponent<Animator>();
        reWardAnim = reWard.GetComponent<Animator>();
        
        attackCooldownSlider.minValue = 0f;
        attackCooldownSlider.maxValue = 1f;
        attackCooldownSlider.value = 1f;

        manager = FindObjectOfType<SlimeManager>();
        bossAnimator = boss.GetComponentInChildren<Animator>();
        
        for (int i = 0; i < bosses.Length; i++)
        {
            bossCooldownRemaining[i] = 0f;
            bossCooldownActive[i] = false;
        }
    }
    
    void Start()
    {
        for (int i = 0; i < bosses.Length; i++)
        {
            string savedTimeStr = PlayerPrefs.GetString($"Boss{i}_NextEnterTime", "0");
            long savedTime = long.Parse(savedTimeStr);
            long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (savedTime > currentTime)
            {
                bossCooldownActive[i] = true;
                bossCooldownRemaining[i] = savedTime - currentTime;
                StartCoroutine(BossCooldownTimer(i));
            }
            else
            {
                bossCooldownActive[i] = false;
                bossCooldownRemaining[i] = 0f;
            }

            UpdateBossCooldownText(i);
        }
    }
    
    void StopDemonBossSkill()
    {
        if (demonSkillCoroutine != null)
        {
            StopCoroutine(demonSkillCoroutine);
            demonSkillCoroutine = null;
        }

        if (debuffOverlay != null)
        {
            var c = debuffOverlay.color;
            c.a = 0;
            debuffOverlay.color = c;
        }

        // 혹시 크리티컬이 감소된 상태에서 UI를 닫을 수도 있음 → 복구 필요
        RestorePlayerCrit();
        UpdateUI();
    }
    
    public void StartBossSpecial(BossData boss)
    {
        StopAndClearShields();
        StopDemonBossSkill();
        StopKingBossSkill();
        
        if (boss == null) return;
        
        if (boss.hasShield)
        {
            currentShield = boss.shieldCount;
            shieldCoroutine = StartCoroutine(ShieldRoutine(boss));
        }
        
        if (boss.canDebuffCrit || boss.canHeal)
        {
            demonSkillCoroutine = StartCoroutine(DemonBossRoutine());
        }
        
        if (boss.canDebuffAttack)
            kingSkillCoroutine = StartCoroutine(KingBossRoutine());
    }
    
    IEnumerator DemonBossRoutine()
    {
        while (currentBoss != null && currentBoss.currentHealth > 0)
        {
            // 📌 체력 회복
            currentBoss.currentHealth = Mathf.Min(currentBoss.maxHealth, currentBoss.currentHealth + 300);
            UpdateBossHealthUI(currentBoss);

            // 📌 크리티컬 확률 감소 시작
            ReducePlayerCrit();
            UpdateUI();
            StartCoroutine(ShowRedEffect(true));

            // 5초 동안 약화 유지
            yield return new WaitForSeconds(5f);

            // 📌 크리티컬 확률 복구
            RestorePlayerCrit();
            UpdateUI();
            
            StartCoroutine(ShowRedEffect(false));

            // 다시 15초 대기 후 반복
            yield return new WaitForSeconds(15f);
        }
    }
    
    void ReducePlayerAttack(int amount)
    {
        if (atkReduced) return;

        originalAtkPower = playerStats.attackPower;
        playerStats.attackPower -= amount;

        if (playerStats.attackPower < 1)
            playerStats.attackPower = 1; // 공격력 최소 1 유지

        atkReduced = true;
        UpdateUI();

        Debug.Log("🔻 왕 슬라임: 공격력 15 감소!");
    }
    
    IEnumerator KingBossRoutine()
    {
        BossData boss = currentBoss;
        if (boss == null) yield break;
    
        while (boss.currentHealth > 0)
        {
            // 15초마다 500 회복
            boss.currentHealth = Mathf.Min(boss.maxHealth, boss.currentHealth + (int)boss.healAmount);
            UpdateBossHealthUI(boss);
    
            // 공격력 디버프 적용
            ReducePlayerAttack(boss.debuffAmount);
            StartCoroutine(ShowRedEffect(true));
    
            yield return new WaitForSeconds(boss.debuffDuration);
    
            // 공격력 복구
            RestorePlayerAttack();
            StartCoroutine(ShowRedEffect(false));
    
            // 나머지 시간 대기 (15 - 5)
            yield return new WaitForSeconds(boss.skillInterval - boss.debuffDuration);
        }
    }

    void RestorePlayerAttack()
    {
        if (!atkReduced) return;

        playerStats.attackPower = originalAtkPower;
        atkReduced = false;
        UpdateUI();

        Debug.Log("🔁 왕 슬라임: 공격력 복구!");
    }

    IEnumerator ShowRedEffect(bool show)
    {
        if (debuffOverlay == null) yield break;

        float targetAlpha = show ? 0.35f : 0f;
        float duration = 0.5f;
        float t = 0;

        Color c = debuffOverlay.color;
        float startAlpha = c.a;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            debuffOverlay.color = c;
            yield return null;
        }

        c.a = targetAlpha;
        debuffOverlay.color = c;
    }
    
    void ReducePlayerCrit()
    {
        if (critReduced) return;

        originalCritChance = playerStats.critChance;
        playerStats.critChance *= 0.5f;
        critReduced = true;

        Debug.Log("🔻 악마 슬라임: 크리티컬 확률 50% 감소!");
    }

    void RestorePlayerCrit()
    {
        if (!critReduced) return;

        playerStats.critChance = originalCritChance;
        critReduced = false;

        Debug.Log("🔁 악마 슬라임: 크리티컬 확률 원상 복구!");
    }
    
    void CreateShieldUI(int count)
    {
        for (int i = 0; i < activeShields.Count; i++)
            if (activeShields[i] != null) Destroy(activeShields[i]);
        activeShields.Clear();
        
        for (int i = 0; i < count; i++)
        {
            GameObject icon = Instantiate(shieldIconPrefab, shieldPanel);
            icon.SetActive(true);
            activeShields.Add(icon);
        }
    }
    
    void ConsumeShield()
    {
        if (activeShields.Count == 0) return;

        int lastIndex = activeShields.Count - 1;
        GameObject lastShield = activeShields[lastIndex];
        if (lastShield == null)
        {
            activeShields.RemoveAt(lastIndex);
            return;
        }
        
        Destroy(lastShield, 0.3f);
        activeShields.RemoveAt(lastIndex);
    }
    
    IEnumerator ShieldRoutine(BossData boss)
    {
        if (boss == null || !boss.hasShield)
            yield break;
        
        while (currentBoss != null && currentBoss.currentHealth > 0 && boss.hasShield)
        {
            currentShield = boss.shieldCount;
            Debug.Log($"💠 {boss.bossName} 보호막 {currentShield}개 생성!");
            CreateShieldUI(currentShield);
            
            float timer = 0f;
            while (timer < boss.shieldInterval)
            {
                if (currentBoss == null || currentBoss != boss || !boss.hasShield)
                {
                    yield break;
                }
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }
    
    public bool IsBossUnlocked(int bossIndex)
    {
        if (bossIndex < 0 || bossIndex >= bosses.Length)
            return false;

        return playerStats.level >= bosses[bossIndex].unlockLevel;
    }

    public bool CanEnterBoss(int bossIndex)
    {
        if (!IsBossUnlocked(bossIndex))
        {
            return false;
        }
        
        return !bossCooldownActive[bossIndex];
    }
    
    void StopAndClearShields()
    {
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
            shieldCoroutine = null;
        }
        
        for (int i = 0; i < activeShields.Count; i++)
        {
            if (activeShields[i] != null)
                Destroy(activeShields[i]);
        }
        activeShields.Clear();

        currentShield = 0;
    }
    
    void StopKingBossSkill()
    {
        if (kingSkillCoroutine != null)
        {
            StopCoroutine(kingSkillCoroutine);
            kingSkillCoroutine = null;
        }

        // 디버프가 걸려 있을 수도 있으니 복구
        RestorePlayerAttack();
    }
    
    public void StartBossCooldown(int bossIndex)
    {
        bossCooldownActive[bossIndex] = true;
        bossCooldownRemaining[bossIndex] = bossCooldownDuration;
        
        long nextEnterTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)bossCooldownDuration;
        PlayerPrefs.SetString($"Boss{bossIndex}_NextEnterTime", nextEnterTime.ToString());
        PlayerPrefs.Save();

        UpdateBossCooldownText(bossIndex);
        StartCoroutine(BossCooldownTimer(bossIndex));
    }

    IEnumerator BossCooldownTimer(int bossIndex)
    {
        while (bossCooldownRemaining[bossIndex] > 0)
        {
            bossCooldownRemaining[bossIndex] -= Time.deltaTime;
            UpdateBossCooldownText(bossIndex);
            yield return null;
        }
        
        bossCooldownRemaining[bossIndex] = 0;
        bossCooldownActive[bossIndex] = false;
        UpdateBossCooldownText(bossIndex);
    }

    void UpdateBossCooldownText(int bossIndex)
    {
        Text txt = bossCooldownText[bossIndex];
        if (txt == null) return;

        if (!bossCooldownActive[bossIndex])
        {
            txt.text = "입장 가능";
            txt.color = new Color32(14, 198, 35, 255);
            return;
        }

        float remain = bossCooldownRemaining[bossIndex];
        int minutes = Mathf.FloorToInt(remain / 60f);
        int seconds = Mathf.FloorToInt(remain % 60f);

        txt.text = $"{minutes:D2}:{seconds:D2} 남음";
        txt.color = Color.red;
    }

    public void OpenBossUI(int bossIndex)
    {
        if (!IsBossUnlocked(bossIndex)) return;
        
        if (!CanEnterBoss(bossIndex)) return;

        if (bossIndex < 0 || bossIndex >= bosses.Length) return;

        StopAndClearShields();
        mainUIPanel.SetActive(false);
        BGMManager.Instance.PlayBossBGM();
        currentBoss = bosses[bossIndex];
        currentBossIndex = bossIndex;
        
        bossTimerSlider.maxValue = currentBoss.timeLimit;
        bossTimerSlider.value = currentBoss.timeLimit;
        
        if (currentBoss.currentHealth <= 0)
            currentBoss.currentHealth = currentBoss.maxHealth;
        
        boss.sprite = currentBoss.bossSprite;
        bossUIPanel.SetActive(true);
        
        if (bossIndex == 0)
        {
            bossAnimator.SetTrigger("Slime_1");
            bossNameText.text = $"<color=#2AE4FF><Boss>\n{currentBoss.bossName}</color>";
        }
        else if (bossIndex == 1)
        {
            bossAnimator.SetTrigger("Slime_2");
            bossNameText.text = $"<color=#BA0E14><Boss>\n{currentBoss.bossName}</color>";
        }
        else
        {
            bossAnimator.SetTrigger("Slime_3");
            bossNameText.text = $"<color=#FCFF00><Boss>\n{currentBoss.bossName}</color>";
        }
        
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(() => StartCoroutine(AttackBoss()));
                
        attackCooldownSlider.maxValue = 1f / playerStats.attackSpeed;
        attackCooldownSlider.value = attackCooldownSlider.maxValue;
        
        if (bossTimerCoroutine != null)
            StopCoroutine(bossTimerCoroutine);
        bossTimerCoroutine = StartCoroutine(StartBossTimer(currentBoss));
        
        UpdateBossHealthUI(currentBoss);
        StartBossSpecial(currentBoss);
    }

    IEnumerator StartBossTimer(BossData boss)
    {
        float remainingTime = boss.timeLimit;
        
        while (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;

            bossTimerSlider.value = remainingTime;
            
            if (boss.currentHealth <= 0)
            {
                remainingTime = 0;
                break;
            }

            yield return null;
        }

        if (boss.currentHealth <= 0)
        {
            GiveBossReward(boss);
            RewardBossUI();
            bossAnimator.SetTrigger("Slime_Dead");
        }
        else
        {
            LoseBossUI();
            bossAnimator.SetTrigger("Slime_Dead");
        }
    }
    
    IEnumerator AttackBoss()
    {
        if (!canAttack || currentBoss == null) yield break;
    
        canAttack = false;
        
        float damage = playerStats.attackPower;
        bool isCrit = Random.Range(0f, 100f) < playerStats.critChance;
        if (isCrit) damage *= playerStats.critDamage;
        
        StartCoroutine(Hit());

        if (currentShield > 0)
        {
            currentShield--;
            ConsumeShield();
        }
        else
        {
            currentBoss.currentHealth -= damage;
            currentBoss.currentHealth = Mathf.Max(0, currentBoss.currentHealth);
            bossFrontHp.value = currentBoss.currentHealth;
        }
        
        StartCoroutine(DelayHpBar(bossDelayHp, currentBoss.currentHealth, 0.5f));
        UpdateBossHealthUI(currentBoss);
        SoundManager.instance.PlayHit();

        if (damageTextPrefab != null && damageTextContainer != null)
        {
            GameObject go = Instantiate(damageTextPrefab, damageTextContainer);
            DamageText dt = go.GetComponent<DamageText>();
            if (dt != null)
            {
                dt.SetText(damage, isCrit);
            }
            
            Vector3 worldPos = boss.transform.position + damageTextWorldOffset;
            Camera cam = Camera.main;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPos);

            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(damageTextContainer, screenPoint, cam, out localPoint);

            RectTransform goRect = go.GetComponent<RectTransform>();
            if (goRect != null)
            {
                goRect.anchoredPosition = localPoint;
            }
        }
        
        float cooldown = 1f / playerStats.attackSpeed;
        attackButton.interactable = false;
        float timer = 0f;
        
        attackCooldownSlider.value = 0f;
        attackCooldownSlider.minValue = 0f;
        attackCooldownSlider.maxValue = 1f;
    
        while (timer < cooldown)
        {
            timer += Time.deltaTime;
            attackCooldownSlider.value = timer / cooldown;
            yield return null;
        }
    
        attackButton.interactable = true;
        canAttack = true;
        attackCooldownSlider.value = 1f;
    }

    IEnumerator DelayHpBar(Slider delayBar, float targetValue, float duration)
    {
        float startValue = delayBar.value;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            delayBar.value = Mathf.Lerp(startValue, targetValue, time / duration);
            yield return null;
        }

        delayBar.value = targetValue;
    }
    
    IEnumerator Hit()
    {
        boss.color = Color.red;
        yield return new WaitForSeconds(0.7f);
        boss.color = Color.white;
    }
    
    void GiveBossReward(BossData boss)
    {
        if (playerStats != null)
        {
            playerStats.AddCoin(boss.coinReward);
            playerStats.AddPixel(boss.pixelReward);
            playerStats.AddExp(boss.expReward);

            if (boss.coinReward > 0) rewardText.text = $"{boss.coinReward} 코인";
            if (boss.pixelReward > 0) rewardText.text = $"{boss.pixelReward} 픽셀";
            if (boss.expReward > 0) rewardText.text = $"{boss.expReward} 경험치";
        }
    }
    
    void RewardBossUI()
    {
        reWardAnim.SetBool("Up", true);
        retreatButton.interactable = false;
        retreatButton.image.color = new Color(1f, 1f, 1f, 0.5f);
    }

    public void LoseBossUI()
    {
        if (bossTimerCoroutine != null)
        {
            StopCoroutine(bossTimerCoroutine);
            bossTimerCoroutine = null;
        }
        loseAnim.SetBool("Up", true);
        retreatButton.interactable = false;
        retreatButton.image.color = new Color(1f, 1f, 1f, 0.5f);
    }

    public void CloseLose()
    {
        loseAnim.SetBool("Down", true);
        bossUIPanel.SetActive(false);
        mainUIPanel.SetActive(true);
        retreatButton.interactable = true;
        retreatButton.image.color = new Color(1f, 1f, 1f, 1f);
        manager.SpawnRandomSlime();

        playerStats.critChance = originalCritChance;
        StartBossCooldown(currentBossIndex);
        StopAndClearShields();
        StopDemonBossSkill();
        StopKingBossSkill();
        playerStats.UpdateBackgroundByLevel();
        BGMManager.Instance.PlayMainBGM();
    }

    public void CloseReWard()
    {
        reWardAnim.SetBool("Down", true);
        bossUIPanel.SetActive(false);
        mainUIPanel.SetActive(true);
        retreatButton.interactable = true;
        retreatButton.image.color = new Color(1f, 1f, 1f, 1f);
        manager.SpawnRandomSlime();
        
        playerStats.critChance = originalCritChance;
        StartBossCooldown(currentBossIndex);
        StopAndClearShields();
        StopDemonBossSkill();
        StopKingBossSkill();
        playerStats.UpdateBackgroundByLevel();
        BGMManager.Instance.PlayMainBGM();
    }

    public void UpdateUI()
    {
        atkText.text = $"공격력\n{(playerStats.attackPower).ToString("F2")}";
        aspText.text = $"공격속도\n{playerStats.attackSpeed:F2}초";
        critText.text = $"크리티컬 확률\n{(playerStats.critChance).ToString("F1")}%";
        critDmgText.text = $"크리티컬 데미지\n{playerStats.critDamage * 100:F2}%";
        coinBonusText.text = $"코인 획득량\n{(playerStats.coinBonus).ToString("F1")}%";
        pixelBonusText.text = $"픽셀 획득량\n{(playerStats.pixelBonus).ToString("F1")}%";
    }

    public void UpdateBossHealthUI(BossData boss)
    {
        bossFrontHp.maxValue = boss.maxHealth;
        bossDelayHp.maxValue = boss.maxHealth;

        bossFrontHp.value = boss.currentHealth;
        bossDelayHp.value = boss.currentHealth;
    }
}
