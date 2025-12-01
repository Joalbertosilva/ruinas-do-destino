using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    public int maxLife = 3;
    private int currentLife;

    private Inimigo inimigo; // referência para acessar o Die()

    void Awake()
    {
        currentLife = maxLife;
        inimigo = GetComponent<Inimigo>();
    }

    public void TakeDamage(int amount)
    {
        currentLife -= amount;

        if (currentLife <= 0)
            Die();
    }

    void Die()
    {
        if (inimigo != null)
            inimigo.Die();
        else
            Destroy(gameObject);
    }
}
