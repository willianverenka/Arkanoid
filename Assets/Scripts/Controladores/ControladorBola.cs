using UnityEngine;

public class ControladorBola : MonoBehaviour
{
    [SerializeField]
    private float velocidadeBase = 6.0f;

    [SerializeField]
    private float velocidadeAtual = 6.0f;

    [SerializeField]
    private ControladorPaleta paleta;

    [SerializeField]
    private GameObject gerenciadorJogo;

    private Rigidbody2D _rigidbody;
    private bool _estaLancada = false;
    private Vector3 _posicaoRelativaPaleta;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _posicaoRelativaPaleta = transform.position - paleta.transform.position;
    }

    private void Update()
    {
        if (!_estaLancada)
        {
            transform.position = paleta.transform.position + _posicaoRelativaPaleta;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Attack"))
            {
                LancarBola();
            }
        }
    }

    private void LancarBola()
    {
        _estaLancada = true;
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        Vector2 direcao = new Vector2(Random.Range(-0.5f, 0.5f), 1.0f).normalized;
        _rigidbody.linearVelocity = direcao * velocidadeAtual;
    }

    private void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Paleta"))
        {
            Vector2 posicaoBola = transform.position;
            Vector2 posicaoPaleta = colisao.gameObject.transform.position;
            float distanciaX = posicaoBola.x - posicaoPaleta.x;
            float larguraPaleta = colisao.collider.bounds.size.x;
            float fatorAngulo = distanciaX / (larguraPaleta / 2.0f);

            Vector2 novaDirecao = new Vector2(fatorAngulo, 1.0f).normalized;
            _rigidbody.linearVelocity = novaDirecao * velocidadeAtual;
        }
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("LimiteInferior"))
        {
            gerenciadorJogo.GetComponent<GerenciadorJogo>().PerderVida();
            ResetarBola();
        }
    }

    private void ResetarBola()
    {
        _estaLancada = false;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.linearVelocity = Vector2.zero;
        transform.position = paleta.transform.position + _posicaoRelativaPaleta;
    }

    public void ResetarParaNovoJogo()
    {
        ResetarBola();
    }

    public void ResetarParaNovoNivel()
    {
        ResetarBola();
    }

    public void AtualizarVelocidade(float novaVelocidade)
    {
        velocidadeAtual = novaVelocidade;
        if (_estaLancada)
        {
            Vector2 direcaoAtual = _rigidbody.linearVelocity.normalized;
            _rigidbody.linearVelocity = direcaoAtual * velocidadeAtual;
        }
    }
}
