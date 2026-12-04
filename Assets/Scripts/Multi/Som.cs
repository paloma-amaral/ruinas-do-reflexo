using System.Collections.Generic;
using UnityEngine;

// toca os sons e as músicas (os arquivos estão em Assets/Resources/Audio)
// pra usar:  Som.Tocar("gema");   Som.Musica("musica_jogo");
public static class Som
{
    private static AudioSource efeitos, musica;
    private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    // cria o objeto que toca o som (só na primeira vez) e não destrói quando troca de cena
    private static void Preparar()
    {
        if (efeitos != null) return;
        var go = new GameObject("Som");
        Object.DontDestroyOnLoad(go);
        efeitos = go.AddComponent<AudioSource>();
        musica = go.AddComponent<AudioSource>();
        musica.loop = true;
    }

    // carrega o arquivo de áudio e guarda no dicionário pra não carregar de novo
    private static AudioClip Pegar(string nome)
    {
        if (!clips.ContainsKey(nome)) clips[nome] = Resources.Load<AudioClip>("Audio/" + nome);
        return clips[nome];
    }

    public static void Tocar(string nome, float volume = 1f)
    {
        Preparar();
        var clip = Pegar(nome);
        if (clip != null) efeitos.PlayOneShot(clip, volume);
    }

    // música de fundo (fica repetindo)
    public static void Musica(string nome, float volume = 0.35f)
    {
        Preparar();
        var clip = Pegar(nome);
        if (clip == null || musica.clip == clip) return;
        musica.clip = clip; musica.volume = volume; musica.Play();
    }
}
