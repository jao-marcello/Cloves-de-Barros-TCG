using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Canais de Áudio")]
    public AudioSource musicaSource; // Deixe Loop = true
    public AudioSource efeitosSource; // Deixe Loop = false

    [Header("Trilhas Sonoras (Músicas)")]
    public AudioClip musicaMenus;
    public AudioClip musicaBatalha;
    public AudioClip musicaRecompensa;

    [Header("Efeitos Sonoros (SFX)")]
    public AudioClip sfxSinoTurno;
    public AudioClip sfxSacrificio;
    public AudioClip sfxJogarCarta;
    public AudioClip sfxDano;

    [Header("Configuração de Cenas")]
    public string nomeCenaBatalha = "BattleScene"; // Coloque o nome exato da sua cena de batalha

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null); // Garante que o objeto esteja na raiz antes do DontDestroyOnLoad
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Garante que a música certa comece assim que o jogo abre
        AoCarregarCena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    // Troca a música automaticamente conforme a cena carregada
    private void AoCarregarCena(Scene cena, LoadSceneMode mode)
    {
        if (cena.name == nomeCenaBatalha)
        {
            TocarMusica(musicaBatalha);
        }
        else
        {
            // Qualquer cena fora da batalha (Menu Principal, Seleção de Deck, etc.) mantém a música dos menus
            TocarMusica(musicaMenus);
        }
    }

    // --- CONTROLE DE MÚSICAS (Sem Sobreposição) ---
    public void TocarMusica(AudioClip novaMusica)
    {
        if (novaMusica == null || musicaSource == null) return;

        // Se a mesma música já estiver tocando, não faz nada (mantém a continuidade entre menus)
        if (musicaSource.clip == novaMusica && musicaSource.isPlaying) return;

        musicaSource.Stop();
        musicaSource.clip = novaMusica;
        musicaSource.loop = true;
        musicaSource.Play();
    }

    public void TocarMusicaRecompensa()
    {
        TocarMusica(musicaRecompensa);
    }

    public void TocarMusicaBatalha()
    {
        TocarMusica(musicaBatalha);
    }

    // --- CONTROLE DE EFEITOS SONOROS (Com Sobreposição) ---
    public void TocarEfeito(AudioClip clip, float volume = 1f)
    {
        if (clip != null && efeitosSource != null)
        {
            efeitosSource.PlayOneShot(clip, volume);
        }
    }

    // Atalhos prontos para chamar de qualquer script ou botão
    public void TocarSino() => TocarEfeito(sfxSinoTurno);
    public void TocarSacrificio() => TocarEfeito(sfxSacrificio);
    public void TocarJogarCarta() => TocarEfeito(sfxJogarCarta);
    public void TocarDano() => TocarEfeito(sfxDano);
}