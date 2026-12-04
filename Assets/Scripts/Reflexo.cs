using UnityEngine;

// o reflexo anda quando o jogador anda, o jogador chama o TentarMover
public class Reflexo : MonoBehaviour
{
    [SerializeField] private LayerMask paredes;

    public void TentarMover(Vector2Int direcao)
    {
        Vector2 alvo = (Vector2)transform.position + (Vector2)direcao;

        foreach (var c in Physics2D.OverlapCircleAll(alvo, 0.1f))
        {
            if (c.CompareTag("Pedra")) return; // reflexo não empurra pedra — fica parado
        }

        if (CelulaLivre(alvo))
        {
            transform.position = alvo;
        }
    }

    private bool CelulaLivre(Vector2 alvo)
    {
        return Physics2D.OverlapCircle(alvo, 0.1f, paredes) == null;
    }
}