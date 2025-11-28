using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimentoPlayer : MonoBehaviour
{
    private float horizontalInput;
    private Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] private float velocidade = 5f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask chaoLayer;

    [Header("Refs")]
    [SerializeField] private Transform peDoPersonagem;

    private bool estaNoChao;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int andandoHash = Animator.StringToHash("andando");
    private int atacandoHash = Animator.StringToHash("atacando");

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
    }

    private void Update()
    {
        // Entrada de movimento imediata
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Flip correto
        if (horizontalInput < 0)
            spriteRenderer.flipX = false;
        else if (horizontalInput > 0)
            spriteRenderer.flipX = true;

        // Checagem do chão
        estaNoChao = Physics2D.OverlapCircle(peDoPersonagem.position, groundCheckRadius, chaoLayer);

        // Atualiza animação andando
        animator.SetBool(andandoHash, Mathf.Abs(horizontalInput) > 0.01f);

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
        // Movimento sem delay
        rb.linearVelocity = new Vector2(horizontalInput * velocidade, rb.linearVelocity.y);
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
