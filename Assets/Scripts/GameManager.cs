using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// controla o jogo nas fases 1 a 3: conta as gemas e mostra a tela de derrota
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;

    [SerializeField] private TMP_Text textoGemas;
    [SerializeField] private TMP_Text textoDerrota;
    [SerializeField] private int totalGemas = 1;

    private int gemasColetadas = 0;
    private bool jogoAcabou = false;

    public bool JogoAcabou => jogoAcabou;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        AtualizarUI();
    }

    void Update()
    {
        if (jogoAcabou && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // a gema chama isso quando o jogador pega
    public void ColetarGema()
    {
        gemasColetadas++;
        AtualizarUI();
    }

    private void AtualizarUI()
    {
        textoGemas.text = $"Gemas: {gemasColetadas}/{totalGemas}";
    }

    // chamado quando o jogador perde (armadilha, luz, pedra...). R reinicia a fase
    public void Perder(string motivo)
    {
        if (jogoAcabou) return;
        jogoAcabou = true;
        if (textoDerrota != null)
        {
            textoDerrota.gameObject.SetActive(true);
            textoDerrota.text = motivo + "\n(pressione R para tentar de novo)";
        }
    }
}