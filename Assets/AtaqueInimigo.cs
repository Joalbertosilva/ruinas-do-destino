using UnityEngine;

public class AtaqueInimigo : MonoBehaviour
{
    public int dano = 2; 
    private Inimigo inimigo;
    private bool jaCausouDano;

    void Awake()
    {
        inimigo = GetComponentInParent<Inimigo>();
    }

    void OnEnable()
    {
        jaCausouDano = false;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((inimigo != null && !inimigo.estaAtacando) ||
            jaCausouDano) return;

        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<PlayerLife>();
            if (player != null)
            {
                player.SetHealth(-dano);
                jaCausouDano = true;
                Debug.Log($"💥 Dano causado: {dano}");
            }
        }
    }
}
