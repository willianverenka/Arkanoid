using System;
using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class GerenciadorTijolos : MonoBehaviour
{
    [SerializeField]
    private GameObject[] prefabsTijolos;

    [SerializeField]
    private int linhasBase = 8;

    [SerializeField]
    private int colunas = 4;

    [SerializeField]
    private float larguraTijolo = 0.64f;

    [SerializeField]
    private float alturaTijolo = 0.32f;

    [SerializeField]
    private float espacamentoY = 0.05f;

    [SerializeField]
    private float posicaoInicialY = -2.5f;

    [SerializeField]
    private GerenciadorJogo gerenciadorJogo;

    private int nivelAtual = 1;
    private float velocidadeBolaAtual = 6.0f;
    private bool _estaCriando = false;

    private void Start()
    {
        Debug.Log("Start() do GerenciadorTijolos chamado");
        Debug.Log("Nível atual: " + nivelAtual);
        CriarTijolos();
    }

    private void CriarTijolos()
    {
        if (_estaCriando)
        {
            Debug.LogWarning("Já está criando tijolos, ignorando chamada duplicada");
            return;
        }

        _estaCriando = true;
        Debug.Log($"Criando tijolos para nível {nivelAtual}");
        Debug.Log($"Colunas configuradas: {colunas}");

        StartCoroutine(CriarTijolosCorrotina());
    }
    

    private IEnumerator CriarTijolosCorrotina()
    {
        yield return null;

        LimparTijolosExistentes();

        if (prefabsTijolos == null || prefabsTijolos.Length == 0)
        {
            Debug.LogError("ERRO: Array de prefabs de tijolos está vazio! Configure os prefabs no Inspector do GerenciadorTijolos.");
            _estaCriando = false;
            yield break;
        }

        int linhasNivel = 4;

        float larguraTelaDisponivel = ObterLarguraTelaDisponivel();

        if (larguraTelaDisponivel <= 0)
        {
            Debug.LogError("ERRO: Não foi possível determinar a largura da tela disponível!");
            _estaCriando = false;
            yield break;
        }

        float larguraGrade = larguraTelaDisponivel * 0.9f;

        float larguraPorColuna = larguraGrade / colunas;
        float espacamentoX = larguraPorColuna - larguraTijolo;

        if (espacamentoX < 0)
        {
            Debug.LogWarning($"AVISO: Espaçamento negativo ({espacamentoX:F2}). Ajustando para 0.0");
            espacamentoX = 0.0f;
        }

        float posicaoInicialX = -larguraGrade / 2.0f;

        int totalTijolos = 0;

        for (int linha = 0; linha < linhasNivel; linha++)
        {
            for (int coluna = 0; coluna < colunas; coluna++)
            {
                int indicePrefab = Random.Range(0, prefabsTijolos.Length);
                GameObject prefab = prefabsTijolos[indicePrefab];

                if (prefab == null)
                {
                    Debug.LogError($"ERRO: Prefab na posição {indicePrefab} é nulo!");
                    continue;
                }

                float posX = posicaoInicialX + (coluna * (larguraTijolo + espacamentoX));
                float posY = posicaoInicialY + (linha * (alturaTijolo + espacamentoY));

                Vector3 posicao = new Vector3(posX, posY, 0);

                GameObject tijolo = Instantiate(prefab, posicao, Quaternion.identity);

                Tijolo componenteTijolo = tijolo.GetComponent<Tijolo>();
                if (componenteTijolo != null)
                {
                    int pontos = CalcularPontosPorLinha(linha);
                    componenteTijolo.DefinirPontos(pontos);
                }

                totalTijolos++;
            }
        }

        Debug.Log($"Nível {nivelAtual}: {colunas} colunas × {linhasNivel} linhas = {totalTijolos} tijolos");
        Debug.Log($"Largura da grade: {larguraGrade:F2} unidades");

        if (gerenciadorJogo != null)
        {
            gerenciadorJogo.DefinirTotalTijolos(totalTijolos);
        }
        else
        {
            Debug.LogError("ERRO: GerenciadorJogo não está configurado no GerenciadorTijolos!");
        }

        yield return new WaitForSeconds(0.1f);

        _estaCriando = false;
    }

    private void LimparTijolosExistentes()
    {
        Tijolo[] tijolosExistentes = FindObjectsOfType<Tijolo>();
        Debug.Log($"Encontrados {tijolosExistentes.Length} tijolos existentes para limpar");
        foreach (Tijolo tijolo in tijolosExistentes)
        {
            Debug.Log($"Destruindo tijolo: {tijolo.name}");
            Destroy(tijolo.gameObject);
        }
    }

    private int CalcularPontosPorLinha(int linha)
    {
        return (8 - linha) * 10;
    }

    private float ObterLarguraTelaDisponivel()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("ERRO: Main Camera não encontrada!");
            return -1f;
        }

        float alturaCamera = 2.0f * mainCamera.orthographicSize;
        float larguraCamera = alturaCamera * mainCamera.aspect;

        float margem = 0.3f;
        float larguraDisponivel = larguraCamera - (margem * 2.0f);

        return larguraDisponivel;
    }

    public void AtualizarParaNivel(int nivel, float velocidade)
    {
        nivelAtual = nivel;
        velocidadeBolaAtual = velocidade;
        CriarTijolos();
    }
}
