using UnityEngine;
using UnityEngine.SceneManagement;

public class Saida : MonoBehaviour
{
    [SerializeField] private GameObject textoVitoria;
    [SerializeField] private string proximaCena = "";

    // quando o jogador encosta na saída mostra a vitória e vai pra próxima fase
    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Jogador"))
        {
            textoVitoria.SetActive(true);
            if (!string.IsNullOrEmpty(proximaCena))
            {
                Invoke(nameof(CarregarProximaFase), 2f);
            }
        }
    }

    private void CarregarProximaFase()
    {
        SceneManager.LoadScene(proximaCena);
    }
}