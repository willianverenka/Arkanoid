using UnityEngine;
using System.Collections;

public class Tijolo : MonoBehaviour
{
    [SerializeField]
    private int pontos = 10;

    [SerializeField]
    private Color corNormal = Color.white;

    [SerializeField]
    private Color corAtingido = Color.red;

    [SerializeField]
    private float tempoParaVoltarCorNormal = 0.1f;

    [SerializeField] 
    private short qtdHits;
    private short vezesAtingidos;

    private SpriteRenderer _spriteRenderer;
    private GerenciadorJogo _gerenciadorJogo;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _gerenciadorJogo = FindObjectOfType<GerenciadorJogo>();
        vezesAtingidos = 0;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = corNormal;
        }

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.isTrigger = false;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.CompareTag("Bola"))
        {
            if (vezesAtingidos + 1 >= qtdHits)
            {
                Destroy(gameObject);
            }

            vezesAtingidos++;
            
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = corAtingido;
            }
            
            StartCoroutine(VoltarCorNormal());

        }
    }

    private IEnumerator VoltarCorNormal()
    {
        yield return new WaitForSeconds(tempoParaVoltarCorNormal);
        
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = corNormal;
        }
    }

    private void OnDestroy()
    {
        GerenciadorPontos gerenciadorPontos = FindObjectOfType<GerenciadorPontos>();
        if (gerenciadorPontos != null)
        {
            gerenciadorPontos.AdicionarPontos(pontos);
        }

        if (_gerenciadorJogo != null)
        {
            _gerenciadorJogo.RemoverTijolo();
        }
    }

    public void DefinirPontos(int valor)
    {
        pontos = valor;
    }
}
