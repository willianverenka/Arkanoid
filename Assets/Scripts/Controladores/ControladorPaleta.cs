using UnityEngine;

public class ControladorPaleta : MonoBehaviour
{
    [SerializeField]
    private float velocidade = 100.0f;

    [SerializeField]
    private float limiteEsquerda = -2.7f;

    [SerializeField]
    private float limiteDireita = 2.7f;

    private void Update()
    {
        float movimentoX = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            movimentoX = -velocidade;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            movimentoX = velocidade;
        }

        transform.Translate(new Vector3(movimentoX * Time.deltaTime, 0, 0));
        Vector3 novaPosicao = transform.position;
        novaPosicao.x = Mathf.Clamp(novaPosicao.x, limiteEsquerda, limiteDireita);
        transform.position = novaPosicao;
    }
}