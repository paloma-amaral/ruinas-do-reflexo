using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// desenha a fase na tela (com os mesmos sprites das fases 1, 2 e 3) e faz as animações
// esse script NÃO decide nada do jogo, só mostra o que a classe Regras calculou
public class VisaoMulti : MonoBehaviour
{
    [Header("Sprites (os mesmos das fases anteriores)")]   // arrastados no inspector
    public Sprite spriteParede;
    public Sprite spriteJogador;
    public Sprite spriteMecanismo;
    public Sprite spritePorta;
    public Sprite spriteArmadilha;
    public Sprite spriteLuz;
    public Sprite spriteAlavanca;
    public Sprite spritePedra;

    private static readonly Color corMecJogador = new Color(0.5f, 0.78f, 0.92f);
    private static readonly Color corPortalJogador = new Color(0.75f, 0.88f, 1f);   // azulado, como o mecanismo do Jogador
    private static readonly Color corPortalReflexo = new Color(1f, 0.75f, 0.9f);    // rosado, como o Reflexo
    private static readonly Color corRosa = new Color(0.94f, 0.66f, 0.81f);
    private static readonly string[] frutas = { "Apple", "Melon", "Pineapple", "Cherries", "Strawberry", "Kiwi", "Orange", "Bananas" };

    private Nivel nivel;
    private Transform raiz;
    private Mover jogador, reflexo;
    private SpriteRenderer mecJogador, mecReflexo, alavanca;
    private SpriteRenderer portalJogador, portalReflexo;   // ficam escondidos até pisar no mecanismo
    private readonly List<Mover> pedras = new List<Mover>();
    private readonly List<GameObject> gemas = new List<GameObject>();

    // os balões usam isso pra saber onde o personagem está
    public Transform TransformJogador { get { return jogador.transform; } }
    public Transform TransformReflexo { get { return reflexo.transform; } }

    // transforma a casa do mapa (x, y) numa posição na tela
    public static Vector3 Mundo(Vector2Int c) { return new Vector3(c.x + 0.5f, c.y + 0.5f, 0f); }

    // ---------------- montar a fase
    public void Construir(Nivel n, EstadoJogo s)
    {
        if (raiz != null) Destroy(raiz.gameObject);   // apaga a fase anterior
        nivel = n;
        raiz = new GameObject("Fase").transform;
        raiz.SetParent(transform, false);
        pedras.Clear(); gemas.Clear();

        // paredes
        for (int x = 0; x < n.largura; x++)
            for (int y = 0; y < n.altura; y++)
                if (n.parede[x, y]) Criar(spriteParede, new Vector2Int(x, y), Color.white, 0, true, 1f);

        // mecanismos, alavanca, armadilhas e luzes (o -1 quer dizer que a fase não tem)
        mecJogador = n.mecJogador.x >= 0 ? Criar(spriteMecanismo, n.mecJogador, corMecJogador, 2, false, 1f) : null;
        mecReflexo = n.mecReflexo.x >= 0 ? Criar(spriteMecanismo, n.mecReflexo, corRosa, 2, false, 1f) : null;
        alavanca = n.alavanca.x >= 0 ? Criar(spriteAlavanca, n.alavanca, Color.white, 2, false, 0.9f) : null;
        foreach (var c in n.armadilhas) Criar(spriteArmadilha, c, Color.white, 2, false, 0.9f);
        foreach (var c in n.luzes) Criar(spriteLuz, c, new Color(corRosa.r, corRosa.g, corRosa.b, 0.8f), 2, false, 0.9f);

        // os portais começam escondidos, o de cada um aparece quando ele pisa no mecanismo dele
        var quadrosPortal = Resources.LoadAll<Sprite>("Portal");
        System.Array.Sort(quadrosPortal, (x, y) => NumeroDoNome(x.name).CompareTo(NumeroDoNome(y.name)));
        portalJogador = CriarPortal(n.saidaJogador, quadrosPortal, 0f, corPortalJogador);
        portalReflexo = CriarPortal(n.saidaReflexo, quadrosPortal, 0.25f, corPortalReflexo);

        // gemas, pedras e os personagens (o reflexo fica rosado e meio transparente)
        for (int i = 0; i < n.gemas.Count; i++) CriarGema(n.gemas[i], i);
        foreach (var c in n.pedras) pedras.Add(CriarMovel(spritePedra, c, Color.white, 5, 0.9f));

        jogador = CriarMovel(spriteJogador, n.inicioJogador, Color.white, 10, 1.1f);
        reflexo = CriarMovel(spriteJogador, n.inicioReflexo, new Color(corRosa.r, corRosa.g, corRosa.b, 0.6f), 9, 1.1f);
        Sincronizar(s);
    }

    // coloca tudo na posição do estado, sem animação
    public void Sincronizar(EstadoJogo s)
    {
        jogador.transform.position = Mundo(s.jogador);
        reflexo.transform.position = Mundo(s.reflexo);
        for (int i = 0; i < gemas.Count; i++) gemas[i].SetActive(!s.gemaPega[i]);
        AtualizarGatilhos(s.gatilhos, false);
    }

    // cria um objeto com sprite na casa c (serve pra quase tudo)
    private SpriteRenderer Criar(Sprite sprite, Vector2Int c, Color cor, int ordem, bool preencher, float tamanho)
    {
        var go = new GameObject(sprite != null ? sprite.name : "objeto");
        go.transform.SetParent(raiz, false);
        go.transform.position = Mundo(c);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = cor; sr.sortingOrder = ordem;
        Ajustar(sr, tamanho, preencher);
        return sr;
    }

    // portal animado (os quadros estão em Resources/Portal). Nasce escondido
    private SpriteRenderer CriarPortal(Vector2Int c, Sprite[] quadros, float atraso, Color cor)
    {
        var sr = Criar(quadros.Length > 0 ? quadros[0] : spritePorta, c, cor, 3, false, 1.15f);
        var anim = sr.gameObject.AddComponent<AnimacaoSimples>();
        anim.quadros = quadros; anim.atraso = atraso; anim.velocidade = 5f;
        sr.enabled = false;
        return sr;
    }

    // objeto que anda (personagens e pedras)
    private Mover CriarMovel(Sprite sprite, Vector2Int c, Color cor, int ordem, float tamanho)
    {
        var sr = Criar(sprite, c, cor, ordem, false, tamanho);
        return sr.gameObject.AddComponent<Mover>();
    }

    private void CriarGema(Vector2Int c, int i)
    {
        // cada gema é uma fruta diferente (i % frutas.Length pra não passar do tamanho da lista)
        var frames = Resources.LoadAll<Sprite>("Frutas/" + frutas[i % frutas.Length]);
        System.Array.Sort(frames, (a, b) => NumeroDoNome(a.name).CompareTo(NumeroDoNome(b.name)));
        var sr = Criar(frames.Length > 0 ? frames[0] : null, c, Color.white, 4, false, 1.1f);
        var anim = sr.gameObject.AddComponent<AnimacaoSimples>();
        anim.quadros = frames; anim.atraso = i * 0.13f;
        gemas.Add(sr.gameObject);
    }

    // pega o número do final do nome do sprite (Apple_3 -> 3) pra colocar os quadros em ordem
    private static int NumeroDoNome(string nome)
    {
        int p = nome.LastIndexOf('_');
        int n; return p >= 0 && int.TryParse(nome.Substring(p + 1), out n) ? n : 0;
    }

    // deixa o sprite do tamanho de uma casa. 'preencher' estica pra virar um quadrado exato
    private static void Ajustar(SpriteRenderer sr, float tamanho, bool preencher)
    {
        if (sr.sprite == null) return;
        Vector2 b = sr.sprite.bounds.size;
        sr.transform.localScale = preencher ? new Vector3(tamanho / b.x, tamanho / b.y, 1f) : Vector3.one * (tamanho / Mathf.Max(b.x, b.y));
    }

    // ---------------- animar um passo
    public void Mostrar(EstadoJogo antes, EstadoJogo depois, Vector2Int direcao)
    {
        // personagens: andam (com um pulinho) ou batem na parede
        if (depois.jogador != antes.jogador) jogador.Ir(Mundo(depois.jogador)); else jogador.Bater(direcao);
        if (depois.reflexo != antes.reflexo) reflexo.Ir(Mundo(depois.reflexo)); else reflexo.Bater(Regras.Espelhar(direcao));

        // pedras: cada pedra vai pra posição nova que está mais perto dela
        // se foi empurrada pro lado e depois caiu, primeiro anda pro lado e depois cai passando por cada casa
        var livres = new List<Vector2Int>(depois.pedras);
        foreach (var p in pedras)
        {
            if (p == null) continue;
            if (livres.Count == 0) continue;
            int melhor = 0; float menor = float.MaxValue;
            for (int i = 0; i < livres.Count; i++)
            {
                float d = Vector3.Distance(p.transform.position, Mundo(livres[i]));
                if (d < menor) { menor = d; melhor = i; }
            }
            Vector3 de = p.transform.position, para = Mundo(livres[melhor]);
            if (Vector3.Distance(de, para) > 0.01f)
                p.EmpurrarECair(new Vector3(para.x, de.y, 0f), para);
            livres.RemoveAt(melhor);
        }

        // gemas que acabaram de ser pegas somem
        for (int i = 0; i < gemas.Count; i++)
            if (depois.gemaPega[i] && !antes.gemaPega[i]) StartCoroutine(SumirGema(gemas[i]));

        if (depois.gatilhos != antes.gatilhos) AtualizarGatilhos(depois.gatilhos, true);
    }

    // liga/desliga mecanismos e mostra os portais conforme o que já foi ativado
    private void AtualizarGatilhos(int g, bool animar)
    {
        Ligar(mecJogador, (g & Nivel.MEC_JOGADOR) != 0, corMecJogador);
        Ligar(mecReflexo, (g & Nivel.MEC_REFLEXO) != 0, corRosa);
        Ligar(alavanca, (g & Nivel.ALAVANCA) != 0, new Color(0.5f, 1f, 0.5f));
        MostrarPortal(portalJogador, nivel.PortalJogadorAtivo(g), animar);
        MostrarPortal(portalReflexo, nivel.PortalReflexoAtivo(g), animar);
    }

    // mecanismo desligado fica escuro, ligado fica na cor dele e fica pulsando
    private static void Ligar(SpriteRenderer sr, bool ligado, Color cor)
    {
        if (sr == null) return;
        sr.color = ligado ? cor : new Color(cor.r * 0.6f, cor.g * 0.6f, cor.b * 0.6f, 1f);
        if (ligado && sr.gameObject.GetComponent<Pulso>() == null) sr.gameObject.AddComponent<Pulso>();
    }

    // o portal só aparece (depois que aparece, fica). Ele surge crescendo e ficando mais forte
    private void MostrarPortal(SpriteRenderer portal, bool ativo, bool animar)
    {
        if (!ativo || portal.enabled) return;
        portal.enabled = true;
        if (animar) StartCoroutine(Surgir(portal));
    }

    private IEnumerator Surgir(SpriteRenderer portal)
    {
        Vector3 tamanho = portal.transform.localScale; Color cor = portal.color;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            if (portal == null) yield break;          // a fase reiniciou no meio da animação
            float k = t / 0.5f;
            portal.transform.localScale = tamanho * k;
            portal.color = new Color(cor.r, cor.g, cor.b, k);
            yield return null;
        }
        if (portal == null) yield break;
        portal.transform.localScale = tamanho; portal.color = cor;
    }

    // a gema cresce e some
    private IEnumerator SumirGema(GameObject g)
    {
        var sr = g.GetComponent<SpriteRenderer>();
        Vector3 esc = g.transform.localScale;
        for (float t = 0; t < 0.25f; t += Time.deltaTime)
        {
            float k = t / 0.25f;
            g.transform.localScale = esc * (1f + k * 0.8f);
            sr.color = new Color(1, 1, 1, 1f - k);
            yield return null;
        }
        g.SetActive(false); g.transform.localScale = esc; sr.color = Color.white;
    }

    // ---------------- fim de jogo
    // pinta de vermelho quem morreu (armadilha = só o jogador, luz = só o reflexo, o resto = os dois)
    public void MostrarDerrota(string motivo)
    {
        bool soJogador = motivo.Contains("armadilha"), soReflexo = motivo.Contains("luz");
        if (!soReflexo) jogador.GetComponent<SpriteRenderer>().color = Color.red;
        if (!soJogador) reflexo.GetComponent<SpriteRenderer>().color = new Color(1f, 0.2f, 0.2f, 0.7f);
    }
}

// move um objeto de uma casa pra outra com um pulinho (personagens e pedras)
public class Mover : MonoBehaviour
{
    private Coroutine rotina;

    public void Ir(Vector3 destino, float duracao = 0.12f)
    {
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(Andar(destino, duracao));
    }

    // pra pedra: vai até 'meio' (o empurrão, na mesma altura) e depois cai reto até 'fim'
    public void EmpurrarECair(Vector3 meio, Vector3 fim)
    {
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(AndarECair(meio, fim));
    }

    private IEnumerator AndarECair(Vector3 meio, Vector3 fim)
    {
        if (Vector3.Distance(transform.position, meio) > 0.01f)
        {
            Vector3 origem = transform.position;
            for (float t = 0; t < 0.12f; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(origem, meio, t / 0.12f);
                yield return null;
            }
            transform.position = meio;
        }
        float casas = Vector3.Distance(meio, fim);
        float duracao = casas * 0.09f;              // cada casa que cai leva 0,09 segundos
        for (float t = 0; t < duracao; t += Time.deltaTime)
        {
            float k = t / duracao;
            transform.position = Vector3.Lerp(meio, fim, k * k * 0.6f + k * 0.4f);   // vai ficando mais rápida, igual gravidade
            yield return null;
        }
        transform.position = fim;
        rotina = null;
    }

    // quando bate na parede só dá uma tremidinha
    public void Bater(Vector2Int direcao)
    {
        if (rotina != null) return;
        rotina = StartCoroutine(Tremer(new Vector3(direcao.x, direcao.y, 0) * 0.12f));
    }

    private IEnumerator Andar(Vector3 destino, float duracao)
    {
        Vector3 origem = transform.position;
        for (float t = 0; t < duracao; t += Time.deltaTime)
        {
            float k = t / duracao;
            transform.position = Vector3.Lerp(origem, destino, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.15f;
            yield return null;
        }
        transform.position = destino;
        rotina = null;
    }

    private IEnumerator Tremer(Vector3 deslocamento)
    {
        Vector3 origem = transform.position;
        for (float t = 0; t < 0.14f; t += Time.deltaTime)
        {
            transform.position = origem + deslocamento * Mathf.Sin(t / 0.14f * Mathf.PI);
            yield return null;
        }
        transform.position = origem;
        rotina = null;
    }
}

// troca os quadros do sprite um atrás do outro (animação das gemas e do portal)
public class AnimacaoSimples : MonoBehaviour
{
    public Sprite[] quadros;
    public float atraso;
    public float velocidade = 14f;   // quadros por segundo
    private SpriteRenderer sr;

    void Awake() { sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        if (quadros == null || quadros.Length == 0) return;
        sr.sprite = quadros[(int)((Time.time + atraso) * velocidade) % quadros.Length];
    }
}

// faz o objeto crescer e diminuir (mecanismo ligado)
public class Pulso : MonoBehaviour
{
    private Vector3 baseEscala;
    void Start() { baseEscala = transform.localScale; }
    void Update() { transform.localScale = baseEscala * (1f + 0.08f * Mathf.Sin(Time.time * 5f)); }
}
