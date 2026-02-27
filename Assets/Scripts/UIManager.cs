using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("플레이어 UI")]
    public Slider expSlider;
    public Text expText;
    public Text levelText;
    public Text coinText;
    public Text pixelText;
    public Text atkText;
    public Text aspText;
    public Text critText;
    public Text critDmgText;
    public Text coinBonusText;
    public Text pixelBonusText;

    public Text levelUpText;
    private Coroutine levelUpRoutine;

    private PlayerStats playerStats;
    
    private bool up1;
    private bool up2;
    private bool up3;
    private bool up4;
    
    [Header("UI")]
    public GameObject stat;
    public Button statButton;
    private Animator statAnim;

    public GameObject weapon;
    public Button weaponButton;
    private Animator weaponAnim;

    public GameObject produce;
    public Button produceButton;
    private Animator produceAnim;

    public GameObject boss;
    public Button bossButton;
    private Animator bossAnim;

    public BossManager bossManager;
    public Text[] bossLockTexts;

    void Start()
    {
        statAnim = stat.GetComponent<Animator>();
        weaponAnim = weapon.GetComponent<Animator>();
        produceAnim = produce.GetComponent<Animator>();
        bossAnim = boss.GetComponent<Animator>();

        playerStats = FindObjectOfType<PlayerStats>();

        UpdateUI();
    }

    public void UpdateBossUnlockUI()
    {
        for (int i = 0; i < bossLockTexts.Length; i++)
        {
            bool unlocked = bossManager.IsBossUnlocked(i);
            
            if (unlocked)
            {
                bossLockTexts[i].text = "입장 가능";
            }
            else
            {
                bossLockTexts[i].text = $"{bossManager.bosses[i].unlockLevel}레벨 해금";
            }
        }
    }

    public void ShowLevelUpMessage()
    {
        if (levelUpRoutine != null)
            StopCoroutine(levelUpRoutine);

        levelUpRoutine = StartCoroutine(LevelUpEffect());
    }
    
    IEnumerator LevelUpEffect()
    {
        levelUpText.gameObject.SetActive(true);

        Vector3 startScale = Vector3.one * 0.6f;
        Vector3 peakScale = Vector3.one * 1.3f;
        Vector3 endScale = Vector3.one;

        levelUpText.transform.localScale = startScale;

        float durationUp = 0.15f;
        float durationDown = 0.15f;
        float t = 0f;
        
        while (t < durationUp)
        {
            t += Time.deltaTime;
            float normalized = t / durationUp;
            levelUpText.transform.localScale = Vector3.Lerp(startScale, peakScale, normalized);
            yield return null;
        }
        
        t = 0;
        while (t < durationDown)
        {
            t += Time.deltaTime;
            float normalized = t / durationDown;
            levelUpText.transform.localScale = Vector3.Lerp(peakScale, endScale, normalized);
            yield return null;
        }
        
        yield return new WaitForSeconds(1.2f);

        levelUpText.gameObject.SetActive(false);
    }

    public void UpdateUI()
    {
        atkText.text = $"공격력\n{(playerStats.attackPower).ToString("F2")}";
        aspText.text = $"공격속도\n{playerStats.attackSpeed:F2}초";
        critText.text = $"크리티컬 확률\n{(playerStats.critChance).ToString("F1")}%";
        critDmgText.text = $"크리티컬 데미지\n{playerStats.critDamage * 100:F2}%";
        coinBonusText.text = $"코인 획득량\n{(playerStats.coinBonus).ToString("F1")}%";
        pixelBonusText.text = $"픽셀 획득량\n{(playerStats.pixelBonus).ToString("F1")}%";

        BossManager.Instance.UpdateUI();
    }
    
    public void UpdateExp(int current, int max, int level)
    {
        expSlider.value = (float)current / max;
        
        expText.text = $"{current} / {max}";
        levelText.text = $"Lv.{level}";
    }

    public void UpdateCoin(double coin)
    {
        coinText.text = $"{System.Math.Floor(coin)}";
    }

    public void UpdatePixel(double pixel)
    {
        pixelText.text = $"{System.Math.Floor(pixel)}";
    }

    public void Stat()
    {
        if (up1 == false)
        {
            up1 = true;
            statAnim.SetBool("Up", true);
            ImageColor1();
            Interactable();
        }
        else
        {
            statAnim.SetBool("Down", true);
            up1 = false;
            StartCoroutine(ImageColor2());
            StartCoroutine(Interactable2());
        }
    }

    public void Weapon()
    {
        if (up2 == false)
        {
            up2 = true;
            weaponAnim.SetBool("Up", true);
            ImageColor1();
            Interactable();
        }
        else
        {
            up2 = false;
            weaponAnim.SetBool("Down", true);
            StartCoroutine(ImageColor2());
            StartCoroutine(Interactable2());
        }
    }

    public void Produce()
    {
        if (up3 == false)
        {
            up3 = true;
            produceAnim.SetBool("Up", true);
            ImageColor1();
            Interactable();
        }
        else
        {
            up3 = false;
            produceAnim.SetBool("Down", true);
            StartCoroutine(ImageColor2());
            StartCoroutine(Interactable2());
        }
    }

    public void Boss()
    {
        if (up4 == false)
        {
            up4 = true;
            bossAnim.SetBool("Up", true);
            ImageColor1();
            Interactable();
        }
        else
        {
            up4 = false;
            bossAnim.SetBool("Down", true);
            StartCoroutine(ImageColor2());
            StartCoroutine(Interactable2());
        }
    }
    
     private void ImageColor1()
    {
        statButton.image.color = new Color(1f, 1f, 1f, 0.5f);
        weaponButton.image.color = new Color(1f, 1f, 1f, 0.5f);
        produceButton.image.color = new Color(1f, 1f, 1f, 0.5f);
        bossButton.image.color = new Color(1f, 1f, 1f, 0.5f);
    }
    
    IEnumerator ImageColor2()
    {
        yield return new WaitForSeconds(0.8f);
        statButton.image.color = new Color(1f, 1f, 1f, 1f);
        weaponButton.image.color = new Color(1f, 1f, 1f, 1f);
        produceButton.image.color = new Color(1f, 1f, 1f, 1f);
        bossButton.image.color = new Color(1f, 1f, 1f, 1f);
    }

    private void Interactable()
    {
        statButton.interactable = false;
        weaponButton.interactable = false;
        produceButton.interactable = false;
        bossButton.interactable = false;
    }

    IEnumerator Interactable2()
    {
        yield return new WaitForSeconds(0.8f);
        statButton.interactable = true;
        weaponButton.interactable = true;
        produceButton.interactable = true;
        bossButton.interactable = true;
    }
}