using UnityEngine;

public class GameSceneLoader : MonoBehaviour
{
    PlayerStats stats;
    GameManager upgrade;

    void Start()
    {
        stats = FindObjectOfType<PlayerStats>();
        upgrade = FindObjectOfType<GameManager>();

        GameData data = SaveManager.Instance.Load();

        if (data != null)
        {
            stats.LoadFromData(data);
            upgrade.LoadFromData(data);
            
            stats.UpdateUI();
            upgrade.UpdateUIAll();
        }
    }
}