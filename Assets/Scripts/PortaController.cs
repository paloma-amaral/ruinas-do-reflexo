using UnityEngine;

// porta das fases 1 a 3: abre quando os dois mecanismos estão pisados
public class PortaController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Collider2D colisor;

    private bool jogadorAtivo;
    private bool reflexoAtivo;
    private bool portaAberta;

    public void DefinirMecanismo(string tag, bool ativo)
    {
        if (tag == "Jogador") jogadorAtivo = ativo;
        else if (tag == "Reflexo") reflexoAtivo = ativo;

        if (!portaAberta && jogadorAtivo && reflexoAtivo)
        {
            AbrirPorta();
        }
    }

    // Usado por portas de condição única, como esta (aberta pela AlavancaPressao)
    public void AbrirDireto()
    {
        if (!portaAberta) AbrirPorta();
    }

    private void AbrirPorta()
    {
        portaAberta = true;
        if (colisor != null) colisor.enabled = false;
        if (sprite != null) sprite.enabled = false;
    }
}