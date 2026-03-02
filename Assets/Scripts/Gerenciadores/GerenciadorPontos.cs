using UnityEngine;
using UnityEngine.UI;

public class GerenciadorPontos : MonoBehaviour
{
    [SerializeField]
    private Text textoPontuacao;

    [SerializeField]
    private Text textoVidas;

    [SerializeField]
    private Text textoNivel;

    private int pontuacao = 0;
    private int nivelAtual = 1;

    private void Start()
    {
        AtualizarInterface();
    }

    public void AdicionarPontos(int pontos)
    {
        pontuacao += pontos;
        AtualizarInterface();
    }

    public void AtualizarVidas(int vidasRestantes)
    {
        if (textoVidas != null)
        {
            textoVidas.text = $"Vidas: {vidasRestantes}";
        }
    }

    public void AtualizarNivel(int nivel)
    {
        nivelAtual = nivel;
        AtualizarInterface();
    }

    private void AtualizarInterface()
    {
        if (textoNivel != null)
        {
            textoNivel.text = $"Fase: {nivelAtual}";
        }

        if (textoPontuacao != null)
        {
            textoPontuacao.text = $"Pontos: {pontuacao}";
        }
    }

    public void ResetarPontuacao()
    {
        pontuacao = 0;
        AtualizarInterface();
        AtualizarVidas(3);
    }

    public int ObterPontuacao()
    {
        return pontuacao;
    }
}