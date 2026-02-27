using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Animation))]
public class Slime : MonoBehaviour
{
    private SlimeData data;
    public float currentHealth;
    private SpriteRenderer sr;
    private SlimeManager manager;
    private Animator animator;

    private float lastHitTime = 0f;
    
    [Header("UI 연결")]
    public Slider hpSlider;
    public Slider hpSliderDelayed;
    public Slider attackCooldownSlider;
    public Button attackButton;
    public GameObject damageTextPrefab;
    
    public GameObject condition;
    public Text conditionText;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        manager = FindObjectOfType<SlimeManager>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (attackCooldownSlider != null)
        {
            attackCooldownSlider.minValue = 0f;
            attackCooldownSlider.maxValue = 1f;
            attackCooldownSlider.value = 1f;
        }
    }
    
    public void UpdateHPUI()
    {
        if (hpSlider != null && hpSliderDelayed != null)
        {
            hpSlider.maxValue = currentHealth;
            hpSlider.value = currentHealth;

            hpSliderDelayed.maxValue = currentHealth;
            hpSliderDelayed.value = currentHealth;
        }
    }

    public void SetData(SlimeData slimeData)
    {
        data = slimeData;
        
        if (animator != null)
            animator.SetTrigger($"Slime_{data.number}");

        float finalMaxHealth = data.maxHealth;
        float rand = Random.Range(0f, 100f);
        if (data.doubleHealthChance > 0f && rand <= data.doubleHealthChance)
        {
            finalMaxHealth *= 2;
            StartCoroutine(StartCondition("체력", 2));
        }
        
        currentHealth = finalMaxHealth;
        sr.sprite = data.slimeSprite;

        if (hpSlider != null)
        {
            hpSlider.maxValue = finalMaxHealth;
            hpSlider.value = finalMaxHealth;

            hpSliderDelayed.maxValue = finalMaxHealth;
            hpSliderDelayed.value = finalMaxHealth;
        }
    }

    public void Setcondition(string st, int num)
    {
        StartCoroutine(StartCondition(st, num));
    }
    
    IEnumerator StartCondition(string st, int num)
    {
        condition.SetActive(true);
    
        conditionText.text = $"{st} {num}배!!";
        conditionText.color = new Color(conditionText.color.r, conditionText.color.g, conditionText.color.b, 0f);
        
        float duration = 0.3f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            conditionText.color = new Color(conditionText.color.r, conditionText.color.g, conditionText.color.b, alpha);
            yield return null;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            conditionText.color = new Color(conditionText.color.r, conditionText.color.g, conditionText.color.b, alpha);
            yield return null;
        }
    
        condition.SetActive(false);
    }


    public void TryTakeDamage(PlayerStats player)
    {
        float cooldown = player.attackSpeed;
        
        if (Time.time - lastHitTime >= player.attackSpeed)
        {
            lastHitTime = Time.time;
            TakeDamage(player);
            StartCoroutine(UpdateCooldownSlider(cooldown));
        }
        else
        {
            Debug.Log("쿨타임");
        }
    }

    IEnumerator UpdateCooldownSlider(float cooldown)
    {
        if (attackCooldownSlider == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < cooldown)
        {
            elapsed += Time.deltaTime;
            attackCooldownSlider.value = Mathf.Clamp01(elapsed / cooldown);
            yield return null;
        }

        attackCooldownSlider.value = 1f;
    }

    public void TakeDamage(PlayerStats player)
    {
        float damage = player.CalculateDamage();
        float targetHealth = currentHealth - damage;
        targetHealth = Mathf.Max(0, targetHealth);
        currentHealth = targetHealth;
        
        if (hpSlider != null)
            hpSlider.value = currentHealth;
        
        if (hpSliderDelayed != null)
            StartCoroutine(SmoothDelayedHP(hpSliderDelayed, currentHealth, 0.5f));
        
        SoundManager.instance.PlayHit();
        StartCoroutine(Hit());
        
        if (damageTextPrefab != null)
        {
            GameObject dmgParent = GameObject.Find("DamageTexts");
            if (dmgParent == null)
            {
                Debug.LogWarning("⚠️ 'DamageTexts' 오브젝트를 찾을 수 없습니다. Canvas 아래에 'DamageTexts'를 만들어주세요.");
                return;
            }

            Canvas parentCanvas = dmgParent.GetComponentInParent<Canvas>();
            if (parentCanvas == null || parentCanvas.renderMode != RenderMode.ScreenSpaceCamera)
            {
                Debug.LogWarning("⚠️ Canvas의 Render Mode가 Screen Space - Camera로 설정되어야 합니다.");
                return;
            }
            
            GameObject dmgTextObj = Instantiate(damageTextPrefab, dmgParent.transform);
            RectTransform rect = dmgTextObj.GetComponent<RectTransform>();
            
            Vector3 worldPos = transform.position + new Vector3(0, 1.5f, 0);
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(Camera.main, worldPos);
            
            RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();
            Vector2 anchoredPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, parentCanvas.worldCamera, out anchoredPos);
            rect.anchoredPosition = anchoredPos;
            
            rect.localScale = Vector3.one;
            
            DamageText dmgText = dmgTextObj.GetComponent<DamageText>();
            if (dmgText != null)
                dmgText.SetText(damage, player.LastAttackWasCrit);
        }

        if (currentHealth <= 0)
            StartCoroutine(Die());
    }
    
    IEnumerator SmoothDelayedHP(Slider delayedSlider, float targetHealth, float duration)
    {
        float startValue = delayedSlider.value;
        float elapsed = 0f;
    
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            delayedSlider.value = Mathf.Lerp(startValue, targetHealth, elapsed / duration);
            yield return null;
        }

        delayedSlider.value = targetHealth;
    }


    IEnumerator Hit()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.7f);
        sr.color = Color.white;
    }

    IEnumerator Die()
    {
        animator.SetTrigger("Slime_Dead");
        manager.GiveReward(data);
        attackButton.interactable = false;
        yield return new WaitForSeconds(1f);
        manager.SpawnRandomSlime();
        attackButton.interactable = true;
    }
}
