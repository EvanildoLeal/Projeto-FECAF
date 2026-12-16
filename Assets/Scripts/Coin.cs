using UnityEngine;

public class Script : MonoBehaviour
{
    public int valorDaMoeda = 1;

    // Cria um espaço no Inspector para você arrastar o arquivo de som da moeda
    public AudioClip somMoeda;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Toca o som na posição da moeda. O volume 1f é o volume padrão.
            if (somMoeda != null)
            {
                AudioSource.PlayClipAtPoint(somMoeda, transform.position, 1f);
            }

            // Soma o valor da moeda
            GameManager.score += valorDaMoeda;

            // Destrói a moeda
            Destroy(gameObject);
        }
    }
}