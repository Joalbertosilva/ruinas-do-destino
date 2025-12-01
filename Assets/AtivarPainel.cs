using UnityEngine;

public class AtivarPainel : MonoBehaviour
{
    // Referência ao painel que será ativado
    public GameObject painel;

    // Quando o player colidir com o collider da porta
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) // Certifique-se que o player tenha a tag "Player"
        {
            if (painel != null)
                painel.SetActive(true); // Ativa o painel

            // Opcional: desativar o collider da porta após o acionamento, se desejar
            // GetComponent<Collider2D>().enabled = false;
        }
    }
}
