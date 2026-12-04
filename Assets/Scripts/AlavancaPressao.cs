using UnityEngine;
using System.Collections;

// alavanca da fase 3: quando a pedra cai nela a pedra afunda e a porta abre
public class AlavancaPressao : MonoBehaviour
{
    [SerializeField] private PortaController portaControlada;
    private bool ativada = false;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (ativada || !outro.CompareTag("Pedra")) return;
        ativada = true;
        StartCoroutine(Afundar(outro.gameObject));
    }

    private IEnumerator Afundar(GameObject pedra)
    {
        float t = 0f;
        Vector3 escalaInicial = pedra.transform.localScale;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            float p = 1f - (t / 0.3f);
            pedra.transform.localScale = escalaInicial * p;
            yield return null;
        }
        Destroy(pedra);
        if (portaControlada != null)
        {
            portaControlada.AbrirDireto();
        }
    }
}