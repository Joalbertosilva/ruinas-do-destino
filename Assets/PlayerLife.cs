using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    [Header("Vida")]
    public int maxLife = 5;
    public int currentLife;

    private Animator anim;
    private readonly int morteTrigger = Animator.StringToHash("morrendo");
    public GameObject objetoParaAtivar; // Este objeto será ativado (o painel de morte)

    void Awake()
    {
        currentLife = maxLife;
        anim = GetComponent<Animator>();
    }

        public void SetHealth(int amount)
    {
        currentLife = Mathf.Clamp(currentLife + amount, 0, maxLife);

        // se quiser, coloca um Debug aqui:
        // Debug.Log($"Vida do player: {currentLife}");

        if (currentLife <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Verifica se o objetoParaAtivar (painel de morte) está definido
        if (objetoParaAtivar != null)
        {
            objetoParaAtivar.SetActive(true); // Ativa o painel de morte
        }

        // animação de morte (se tiver no Animator)
        if (anim != null)
            anim.SetTrigger(morteTrigger);

        // Desabilita a física do player após a morte
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Para qualquer movimento
            rb.simulated = false; // Desativa a física
        }

        // Opcional: desativar o collider (se quiser que o player não interaja mais com o mundo)
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        // Destroi o player depois de 1 segundo (ou pode trocar por respawn ou cena de fim)
        Destroy(gameObject, 1f);
    }
}
