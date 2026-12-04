using UnityEngine;

// controla o jogador nas fases 1 a 3 (anda uma casa por vez com as setas ou WASD)
public class Jogador : MonoBehaviour
{
    [SerializeField] private LayerMask paredes;
    [SerializeField] private Reflexo reflexo;

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.JogoAcabou) return;

        // lê a tecla apertada
        Vector2Int direcao = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) direcao = Vector2Int.right;
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) direcao = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) direcao = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) direcao = Vector2Int.down;

        if (direcao != Vector2Int.zero)
        {
            Vector2 posJogadorAntes = transform.position;
            Vector2 posReflexoAntes = reflexo != null ? (Vector2)reflexo.transform.position : Vector2.zero;

            // casa pra onde o jogador quer ir
            Vector2 alvo = posJogadorAntes + (Vector2)direcao;
            Collider2D pedraNaCelula = EncontrarPorTag(alvo, "Pedra");

            if (pedraNaCelula != null)
            {
                TentarEmpurrar(pedraNaCelula, alvo, direcao);
            }
            else if (CelulaLivre(alvo))
            {
                transform.position = alvo;
            }

            // o reflexo anda espelhado: esquerda/direita invertido, cima/baixo igual
            if (reflexo != null)
            {
                Vector2Int direcaoEspelhada = new Vector2Int(-direcao.x, direcao.y);
                reflexo.TentarMover(direcaoEspelhada);

                Vector2 posJogadorDepois = transform.position;
                Vector2 posReflexoDepois = reflexo.transform.position;

                // perde se ficarem na mesma casa ou trocarem de lugar
                bool mesmaCelula = Vector2.Distance(posJogadorDepois, posReflexoDepois) < 0.1f;
                bool trocaramDeLugar = Vector2.Distance(posJogadorDepois, posReflexoAntes) < 0.1f
                                    && Vector2.Distance(posReflexoDepois, posJogadorAntes) < 0.1f;

                if ((mesmaCelula || trocaramDeLugar) && GameManager.Instancia != null)
                {
                    string motivo = mesmaCelula
                        ? "Você e o Reflexo se cruzaram!"
                        : "Você e o Reflexo trocaram de lugar — isso também conta como cruzar!";
                    GameManager.Instancia.Perder(motivo);
                }
            }
        }
    }

    private void TentarEmpurrar(Collider2D pedra, Vector2 celulaDaPedra, Vector2Int direcao)
    {
        Vector2 celulaAlem = celulaDaPedra + (Vector2)direcao;

        if (!CelulaLivre(celulaAlem)) return; // parede na frente da pedra — nada se move

        if (EncontrarPorTag(celulaAlem, "Pedra") != null) return; // outra pedra no caminho — travada

        bool vaiEsmagarReflexo = EncontrarPorTag(celulaAlem, "Reflexo") != null;

        Pedra script = pedra.GetComponent<Pedra>();
        if (script != null) script.EmpurrarPara(celulaAlem);
        transform.position = celulaDaPedra;

        if (vaiEsmagarReflexo && GameManager.Instancia != null)
        {
            GameManager.Instancia.Perder("A pedra caiu em cima do Reflexo!");
        }
    }

    // true se não tem parede na casa
    private bool CelulaLivre(Vector2 alvo)
    {
        return Physics2D.OverlapCircle(alvo, 0.1f, paredes) == null;
    }

    // procura um objeto com aquela tag dentro da casa
    private Collider2D EncontrarPorTag(Vector2 celula, string tag)
    {
        foreach (var c in Physics2D.OverlapCircleAll(celula, 0.1f))
        {
            if (c.CompareTag(tag)) return c;
        }
        return null;
    }
}