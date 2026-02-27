using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class AutoSaveManager : MonoBehaviour
{
    public static AutoSaveManager Instance;

    public float autoSaveInterval = 60f; // 10초마다 저장
    public Button saveButton;

    private PlayerStats player;
    private GameManager upgrade;
    private WeaponManager weaponManager;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        weaponManager = FindObjectOfType<WeaponManager>();
        
        StartCoroutine(AutoSaveRoutine());
    }

    IEnumerator AutoSaveRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(autoSaveInterval);
            SaveData();
        }
    }
    
    void OnApplicationQuit()
    {
        SaveData();
    }
    
    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveData();
        }
    }

    public void SaveData()
    {
        player = FindObjectOfType<PlayerStats>();
        upgrade = FindObjectOfType<GameManager>();

        if (player == null || upgrade == null)
            return;

        GameData data = new GameData();

        player.SaveToData(data);
        upgrade.SaveToData(data);

        SaveManager.Instance.Save(data);
        Debug.Log("자동 저장 완료");
    }

    public void Save()
    {
        SaveData();
        StartCoroutine(StartSave());
        weaponManager.SaveWeaponData();
    }

    IEnumerator StartSave()
    {
        saveButton.interactable = false;
        saveButton.image.color = new Color(1f, 1f, 1f, 0.5f);
        yield return new WaitForSeconds(2f);
        saveButton.interactable = true;
        saveButton.image.color = new Color(1f, 1f, 1f, 1f);
    }
}