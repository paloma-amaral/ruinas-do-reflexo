using UnityEngine;

// gema: o jogador pega e soma no contador
public class Gema : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Jogador"))
        {
            GameManager.Instancia.ColetarGema();
            Destroy(gameObject);
        }
    }
}