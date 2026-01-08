using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 10;
    public int currentHP;
    public TextMeshProUGUI hpText;
    public string gameOverSceneName = "GameOver";

    void Awake()
    {
        currentHP = maxHP;
        UpdateUI();
    }

    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;
        if (currentHP < 0) currentHP = 0;
        UpdateUI();
        if (currentHP == 0) Die();
    }

    void Die()
    {
        SceneManager.LoadScene(gameOverSceneName);
    }

    public void UpdateUI()
    {
        if (hpText != null)
            hpText.text = "HP: " + currentHP + "/" + maxHP;
    }
}
