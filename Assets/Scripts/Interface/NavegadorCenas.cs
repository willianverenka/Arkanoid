using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegadorCenas : MonoBehaviour
{
    private void Update()
    {
        if (Input.anyKeyDown)
        {
            string nomeCenaAtual = SceneManager.GetActiveScene().name;

            if (nomeCenaAtual == "CenaApresentacao")
            {
                SceneManager.LoadScene("CenaJogo");
            }
            else if (nomeCenaAtual == "CenaVitoria" || nomeCenaAtual == "CenaDerrota")
            {
                SceneManager.LoadScene("CenaApresentacao");
            }
        }
    }
}