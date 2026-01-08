using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int kills;
    public TextMeshProUGUI killsText;

    public GameObject healthPickupPrefab;
    public GameObject damagePickupPrefab;
    public GameObject speedPickupPrefab;

    public Transform[] spawnPoints; 

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        UpdateKillsUI();
    }

    public void AddKill()
    {
        kills++;
        UpdateKillsUI();

        if (kills % 5 == 0)
            SpawnPowerUp();
    }

    void UpdateKillsUI()
    {
        if (killsText != null)
            killsText.text = "Kills: " + kills;
    }

    void SpawnPowerUp()
    {
        if (spawnPoints.Length == 0) return;

        int randomPoint = Random.Range(0, spawnPoints.Length);
        int randomType = Random.Range(0, 3);

        GameObject prefab = null;

        switch (randomType)
        {
            case 0: prefab = healthPickupPrefab; break;
            case 1: prefab = damagePickupPrefab; break;
            case 2: prefab = speedPickupPrefab; break;
        }

        Instantiate(prefab, spawnPoints[randomPoint].position, Quaternion.identity);
    }
}
