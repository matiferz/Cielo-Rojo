
using UnityEngine;

public class HP : MonoBehaviour
{
    [SerializeField] private float HPAmount;
    [SerializeField] private float MaxHP;
    [SerializeField] private HPBar hpbar;

    private PlayerDamageFlash damageFlash;

    public GameObject pantallaGameOver;

    private void Start()
    {
        HPAmount = MaxHP;

        HPBar.Instance.InitializeHPBar(HPAmount);

        damageFlash = GetComponent<PlayerDamageFlash>();
    }

    public void TakeDamage(int damage)
    {
        HPAmount -= damage;

        HPBar.Instance.ChangeCurrentHP(HPAmount);

        // Sonido de daño mediante el Singleton
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirDanio();
        }

        if (damageFlash != null)
        {
            damageFlash.Parpadear();
        }

        if (HPAmount <= 0)
        {
            Die();
        }
    }

    public void GainHealth(int health)
    {
        HPAmount += health;
        HPBar.Instance.ChangeCurrentHP(HPAmount);
    }

    private void Die()
    {
        if (pantallaGameOver != null)
        {
            pantallaGameOver.SetActive(true);
        }

        Time.timeScale = 0f;
        Destroy(gameObject);
    }
}
