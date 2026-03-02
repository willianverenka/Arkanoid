using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorJogo : MonoBehaviour
{
    [SerializeField]
    private int vidas = 3;

    [SerializeField]
    private int totalTijolos = 0;

    [SerializeField]
    private ControladorBola bola;

    [SerializeField]
    private string cenaVitoria = "CenaVitoria";

    [SerializeField]
    private string cenaDerrota = "CenaDerrota";

    private bool jogoAtivo = true;
    private int nivelAtual = 1;
    private bool jogoEmProgresso = true;
    private float velocidadeBolaBase = 6.0f;

    public void RemoverTijolo()
    {
        if (totalTijolos > 0)
        {
            totalTijolos--;
            Debug.Log($"Tijolo removido. Restantes: {totalTijolos}");
            VerificarVitoria();
        }
        else
        {
            Debug.LogWarning($"Tentativa de remover tijolo com contador zerado ou negativo: {totalTijolos}");
        }
    }

    public void PerderVida()
    {
        if (!jogoAtivo)
        {
            return;
        }

        vidas--;
        GerenciadorPontos gerenciadorPontos = FindObjectOfType<GerenciadorPontos>();
        if (gerenciadorPontos != null)
        {
            gerenciadorPontos.AtualizarVidas(vidas);
        }

        if (vidas <= 0)
        {
            jogoAtivo = false;
            Invoke("CarregarCenaDerrota", 1.0f);
        }
    }

    private void VerificarVitoria()
    {
        if (totalTijolos <= 0)
        {
            jogoAtivo = false;
            Invoke("AvancarParaProximoNivel", 0.5f);
        }
    }

    private void AvancarParaProximoNivel()
    {
        nivelAtual++;
        Debug.Log($"Avançando para nível {nivelAtual}");

        float velocidadeNivel = ObterVelocidadeNivel(nivelAtual);
        Debug.Log($"Velocidade do nível {nivelAtual}: {velocidadeNivel:F2}");

        GerenciadorTijolos gerenciadorTijolos = FindObjectOfType<GerenciadorTijolos>();
        if (gerenciadorTijolos != null)
        {
            gerenciadorTijolos.AtualizarParaNivel(nivelAtual, velocidadeNivel);
        }

        if (bola != null)
        {
            bola.AtualizarVelocidade(velocidadeNivel);
            bola.ResetarParaNovoNivel();
        }

        GerenciadorPontos gerenciadorPontos = FindObjectOfType<GerenciadorPontos>();
        if (gerenciadorPontos != null)
        {
            gerenciadorPontos.AtualizarNivel(nivelAtual);
        }

        totalTijolos = 0;
        jogoAtivo = true;
    }

    private float ObterVelocidadeNivel(int nivel)
    {
        return velocidadeBolaBase * Mathf.Pow(1.1f, nivel - 1);
    }

    private void CarregarCenaVitoria()
    {
        SceneManager.LoadScene(cenaVitoria);
    }

    private void CarregarCenaDerrota()
    {
        SceneManager.LoadScene(cenaDerrota);
    }

    public void DefinirTotalTijolos(int quantidade)
    {
        if (quantidade >= 0)
        {
            totalTijolos = quantidade;
            Debug.Log($"Total de tijolos definido: {totalTijolos}");
        }
        else
        {
            Debug.LogError($"Tentativa de definir total de tijolos negativo: {quantidade}");
        }
    }

    public int ObterNumeroNivel()
    {
        return nivelAtual;
    }

    public float ObterVelocidadeBola()
    {
        return ObterVelocidadeNivel(nivelAtual);
    }

    public void ResetarJogo()
    {
        nivelAtual = 1;
        vidas = 3;
        totalTijolos = 0;
        jogoAtivo = true;
        jogoEmProgresso = true;

        float velocidadeNivel = ObterVelocidadeNivel(nivelAtual);
        Debug.Log($"Jogo resetado. Nível: {nivelAtual}, Velocidade: {velocidadeNivel:F2}");

        GerenciadorTijolos gerenciadorTijolos = FindObjectOfType<GerenciadorTijolos>();
        if (gerenciadorTijolos != null)
        {
            gerenciadorTijolos.AtualizarParaNivel(nivelAtual, velocidadeNivel);
        }

        if (bola != null)
        {
            bola.AtualizarVelocidade(velocidadeNivel);
            bola.ResetarParaNovoJogo();
        }

        GerenciadorPontos gerenciadorPontos = FindObjectOfType<GerenciadorPontos>();
        if (gerenciadorPontos != null)
        {
            gerenciadorPontos.ResetarPontuacao();
            gerenciadorPontos.AtualizarNivel(nivelAtual);
        }
    }

    public void IniciarJogo()
    {
        float velocidadeNivel = ObterVelocidadeNivel(nivelAtual);
        Debug.Log($"Iniciando jogo. Nível: {nivelAtual}, Velocidade: {velocidadeNivel:F2}");

        GerenciadorTijolos gerenciadorTijolos = FindObjectOfType<GerenciadorTijolos>();
        if (gerenciadorTijolos != null)
        {
            gerenciadorTijolos.AtualizarParaNivel(nivelAtual, velocidadeNivel);
        }
    }
}
