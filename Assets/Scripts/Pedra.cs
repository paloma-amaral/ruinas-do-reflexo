using UnityEngine;
using System.Collections;

// pedra das fases 1 a 3: depois de empurrada ela cai até achar algo embaixo
public class Pedra : MonoBehaviour
{
    [SerializeField] private LayerMask paredes;
    private bool caindo = false;

    public void EmpurrarPara(Vector2 destino)
    {
        transform.position = destino;
        if (!caindo) StartCoroutine(TentarCair());
    }

    private IEnumerator TentarCair()
    {
        caindo = true;

        while (true)
        {
            Vector2 abaixo = (Vector2)transform.position + Vector2.down;

            if (Physics2D.OverlapCircle(abaixo, 0.1f, paredes) != null) break; // parede/chão — pousa aqui
            if (EncontrarPorTag(abaixo, "Pedra") != null) break; // outra pedra embaixo — pousa em cima dela
            if (EncontrarPorTag(abaixo, "Jogador") != null) break; // jogador embaixo — pousa em cima dele

            bool vaiEsmagarReflexo = EncontrarPorTag(abaixo, "Reflexo") != null;

            yield return new WaitForSeconds(0.12f);
            transform.position = abaixo;

            if (vaiEsmagarReflexo)
            {
                if (GameManager.Instancia != null)
                {
                    GameManager.Instancia.Perder("A pedra caiu em cima do Reflexo!");
                }
                break;
            }
        }

        caindo = false;
    }

    private Collider2D EncontrarPorTag(Vector2 celula, string tag)
    {
        foreach (var c in Physics2D.OverlapCircleAll(celula, 0.1f))
        {
            if (c.CompareTag(tag)) return c;
        }
        return null;
    }
}