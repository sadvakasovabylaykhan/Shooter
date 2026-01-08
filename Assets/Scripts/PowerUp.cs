using UnityEngine;
using System.Collections;

public enum PowerUpType { Health, Damage, Speed }

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public int amount = 1;
    public float duration = 5f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        PlayerHealth ph = collision.GetComponent<PlayerHealth>();
        PlayerMovement pm = collision.GetComponent<PlayerMovement>();
        Bullet b = collision.GetComponentInChildren<Bullet>(); 

        switch (type)
        {
            case PowerUpType.Health:
                if (ph != null)
                {
                    ph.currentHP += amount;
                    if (ph.currentHP > ph.maxHP) ph.currentHP = ph.maxHP;
                    ph.UpdateUI();
                }
                break;

            case PowerUpType.Speed:
                if (pm != null)
                    StartCoroutine(TemporaryBuff(() => pm.moveSpeed += amount, () => pm.moveSpeed -= amount));
                break;

            case PowerUpType.Damage:
                if (b != null)
                    StartCoroutine(TemporaryBuff(() => b.damage += amount, () => b.damage -= amount));
                break;
        }

        Destroy(gameObject);
    }

    IEnumerator TemporaryBuff(System.Action apply, System.Action remove)
    {
        apply.Invoke();
        yield return new WaitForSeconds(duration);
        remove.Invoke();
    }
}
