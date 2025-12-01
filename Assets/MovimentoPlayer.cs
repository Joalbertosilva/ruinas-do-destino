using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimentoPlayer : MonoBehaviour
{
    private float horizontalInput;
    private Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] private float velocidade = 2f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask chaoLayer;

    [Header("Refs")]
    [SerializeField] private Transform peDoPersonagem;
    public GameObject ataqueArea; // 🔹 ATACAR como no personagem antigo
    public PlayerLife playerLife; // 🔹 Referência para vida

    private bool estaNoChao;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int andandoHash = Animator.StringToHash("andando");
    private int atacandoHash = Animator.StringToHash("atacando");
    private int pulandoHash = Animator.StringToHash("pulando");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (peDoPersonagem == null)
        {
            Transform t = transform.Find("peDoPersonagem");
            if (t != null) peDoPersonagem = t;
        }

        if (playerLife == null)
            playerLife = GetComponent<PlayerLife>();

        if (ataqueArea != null)
            ataqueArea.SetActive(false); // Área de ataque desativa no início
    }

    private void Update()
    {
        // Movimento
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Flip
        if (horizontalInput < 0)
            spriteRenderer.flipX = false;
        else if (horizontalInput > 0)
            spriteRenderer.flipX = true;

        // Checa chão
        estaNoChao = Physics2D.OverlapCircle(peDoPersonagem.position, groundCheckRadius, chaoLayer);

        // Animações
        animator.SetBool(andandoHash, Mathf.Abs(horizontalInput) > 0.01f);
        animator.SetBool(pulandoHash, !estaNoChao);

        // Ataque
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger(atacandoHash);
        }

        // Pulo
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && estaNoChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            estaNoChao = false;
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * velocidade, rb.linearVelocity.y);
    }

    // ============================================================
    //     🔥 MÉTODOS CHAMADOS PELA ANIMAÇÃO (como personagem antigo)
    // ============================================================

    public void AtivarAtaque()
    {
        if (ataqueArea != null)
            ataqueArea.SetActive(true);
    }

    public void DesativarAtaque()
    {
        if (ataqueArea != null)
            ataqueArea.SetActive(false);
    }

    // ============================================================
    //     🔥 DANO RECEBIDO (caso inimigos ataquem você)
    // ============================================================

    public void TomarDano(int valor)
    {
        if (playerLife != null)
            playerLife.SetHealth(-valor);
    }

    private void OnDrawGizmosSelected()
    {
        if (peDoPersonagem != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(peDoPersonagem.position, groundCheckRadius);
        }
    }
}
