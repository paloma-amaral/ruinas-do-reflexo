using UnityEngine;

// botão no chão: avisa a porta se o jogador (ou o reflexo) está em cima dele
public class Mecanismo : MonoBehaviour
{
    [SerializeField] private string tagAlvo = "Jogador"; // ou "Reflexo"
    [SerializeField] private PortaController porta;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag(tagAlvo))
        {
            porta.DefinirMecanismo(tagAlvo, true);
        }
    }

    private void OnTriggerExit2D(Collider2D outro)
    {
        if (outro.CompareTag(tagAlvo))
        {
            porta.DefinirMecanismo(tagAlvo, false);
        }
    }
}