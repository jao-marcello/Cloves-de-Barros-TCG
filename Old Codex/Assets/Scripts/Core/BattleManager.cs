using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    [Header("Gerenciadores Conectados")]
    public EnemyManager enemyManager;
    public GrimorioManager grimorioManager;

    [Header("Vida dos Jogadores")]
    public int vidaJogador = 15;
    public int vidaInimigo = 15;
    public TextMeshProUGUI textoVidaJogadorUI;
    public TextMeshProUGUI textoVidaInimigoUI;

    [Header("Controle de Turnos")]
    public bool turnoDoJogador = true;
    public int turnoAtual = 1;
    public bool jogoFinalizado = false; // Trava o jogo se alguém morrer

    [Header("Navegação")]
    public int indiceCenaMenu = 0;

    [Header("Recursos do Jogador")]
    public int sangueAtual = 0;
    public bool modoSacrificioAtivo = false;
    public GameObject objetoAdaga;

    public int manaAtual = 1;
    public int manaMaxima = 1;
    public int limiteMana = 5;

    [Header("UI dos Recursos")]
    public TextMeshProUGUI textoSangueUI;
    public TextMeshProUGUI textoManaUI;

    [Header("Board Configuration")]
    public List<BoardSlot> playerSlots;
    public List<BoardSlot> enemySlots;

    [Header("Progressão e Recompensas")]
    public SessaoAtualSO sessaoAtual;
    public RewardManager rewardManager;
    public TextMeshProUGUI textoVidasRunUI;
    public TextMeshProUGUI textoContagemInimigosUI;

    [Header("Indicadores Visuais de Turno")]
    public GameObject cranioJogadorBrilhando; // Sprite/objeto superior do crânio de baixo
    public GameObject cranioInimigoBrilhando; // Sprite/objeto superior do crânio de cima
    public GameObject vinhetaTurnoInimigo;    // Opcional: deixe vazio por enquanto se não for usar agora
    public GameObject vinhetaTurnoJogador;    // Opcional: deixe vazio por enquanto se não for usar agora

    [Header("Visual do Inimigo / Chefe")]
    public Image imagemInimigoUI;             // Arraste aqui se o retrato estiver no Canvas
    public SpriteRenderer spriteInimigoCena;  // OU arraste aqui se o sprite estiver na mesa 3D
    public Sprite spriteInimigoNormal;
    public Sprite spriteBoss;

    [Header("Telas de Fim de Campanha")] // <-- ADICIONE ESTE BLOCO
    public GameObject painelVitoriaFinal;
    public GameObject painelDerrotaFinal;


    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        bool ehChefe = (sessaoAtual != null && sessaoAtual.EhBatalhaDeChefe());

        if (ehChefe)
        {
            vidaInimigo = 30;
            Debug.Log("⚠️ BATALHA DE CHEFE INICIADA!");
        }

        AtualizarUI();
        AtualizarIndicadorDeTurno(); // Garante que o crânio do jogador comece aceso no Turno 1
        AtualizarVisualInimigo(ehChefe);
    }

    private void AtualizarVisualInimigo(bool ehChefe)
    {
        Sprite spriteEscolhido = ehChefe ? spriteBoss : spriteInimigoNormal;

        if (spriteEscolhido == null) return;

        // Troca o sprite se estiver usando UI (Image)
        if (imagemInimigoUI != null)
            imagemInimigoUI.sprite = spriteEscolhido;

        // Troca o sprite se estiver usando objeto na cena (SpriteRenderer)
        if (spriteInimigoCena != null)
            spriteInimigoCena.sprite = spriteEscolhido;
    }

    private void AtualizarIndicadorDeTurno()
    {
        if (cranioJogadorBrilhando != null)
            cranioJogadorBrilhando.SetActive(turnoDoJogador);

        if (cranioInimigoBrilhando != null)
            cranioInimigoBrilhando.SetActive(!turnoDoJogador);

        // Já deixa o gancho pronto para quando você quiser adicionar a vinheta
        if (vinhetaTurnoJogador != null)
            vinhetaTurnoJogador.SetActive(turnoDoJogador);

        if (vinhetaTurnoInimigo != null)
            vinhetaTurnoInimigo.SetActive(!turnoDoJogador);
    }
    // --- FUNÇÕES DE RECURSOS E VIDA ---
    public void AdicionarSangue(int quantidade) { sangueAtual += quantidade; AtualizarUI(); }
    public void GastarSangue(int quantidade) { sangueAtual -= quantidade; AtualizarUI(); }
    public void GastarMana(int quantidade) { manaAtual -= quantidade; AtualizarUI(); }

    public void ToggleModoSacrificio()
    {
        SetModoSacrificio(!modoSacrificioAtivo);
    }

    public void SetModoSacrificio(bool ativo)
    {
        modoSacrificioAtivo = ativo;

        // Desativa a adaga na mesa enquanto o modo sacrifício estiver ativo (e reativa ao sair)
        if (objetoAdaga != null)
        {
            objetoAdaga.SetActive(!modoSacrificioAtivo);
        }
    }

    private void AtualizarUI()
    {
        if (textoSangueUI != null) textoSangueUI.text = sangueAtual.ToString();
        if (textoManaUI != null) textoManaUI.text = $"{manaAtual}/{manaMaxima}";
        if (textoVidaJogadorUI != null) textoVidaJogadorUI.text = vidaJogador.ToString();
        if (textoVidaInimigoUI != null) textoVidaInimigoUI.text = vidaInimigo.ToString();

        if (sessaoAtual != null)
        {
            if (textoVidasRunUI != null)
                textoVidasRunUI.text = sessaoAtual.vidasRestantes.ToString();

            if (textoContagemInimigosUI != null && sessaoAtual.encontrosDaCampanha != null)
            {
                int encontroAtual = sessaoAtual.indiceBatalhaAtual + 1;
                int totalEncontros = sessaoAtual.encontrosDaCampanha.Count;

                // Mostra "Inimigo: 1/5" até "Inimigo: 5/5" no Boss
                textoContagemInimigosUI.text = $"Inimigo: {encontroAtual}/{totalEncontros}";
            }
        }
    }

    // --- SISTEMA DE DANO DIRETO E GAME OVER ---
    public void CausarDanoAoInimigo(int dano)
    {
        vidaInimigo -= dano;
        AtualizarUI();
        Debug.Log($"Inimigo tomou {dano} de dano! Vida restante: {vidaInimigo}");

        if (vidaInimigo <= 0) FinalizarJogo(true);
    }

    public void CausarDanoAoJogador(int dano)
    {
        vidaJogador -= dano;
        AtualizarUI();
        Debug.Log($"Jogador tomou {dano} de dano! Vida restante: {vidaJogador}");

        if (vidaJogador <= 0) FinalizarJogo(false);
    }

    private void FinalizarJogo(bool jogadorVenceu)
    {
        jogoFinalizado = true;

        if (jogadorVenceu)
        {
            if (sessaoAtual != null && sessaoAtual.EhBatalhaDeChefe())
            {
                Debug.Log("👑 VOCÊ DERROTOU O CHEFE FINAL E VENCEU A CAMPANHA!");
                if (AudioManager.Instance != null) AudioManager.Instance.TocarMusicaRecompensa();
                if (painelVitoriaFinal != null) painelVitoriaFinal.SetActive(true); // <-- ATUALIZADO
            }
            else
            {
                Debug.Log("🏆 Vitória! Escolha sua recompensa.");
                if (rewardManager != null)
                {
                    rewardManager.AbrirTelaDeRecompensa();
                }
            }
        }
        else
        {
            // O jogador perdeu a luta: desconta 1 das 2 vidas da campanha
            sessaoAtual.vidasRestantes--;
            AtualizarUI();

            if (sessaoAtual.vidasRestantes > 0)
            {
                Debug.Log($"🕯️ Uma vela se apagou! Você ainda tem {sessaoAtual.vidasRestantes} vida. Tentando novamente...");
                StartCoroutine(ReiniciarBatalhaAtual());
            }
            else
            {
                Debug.Log("💀 FIM DE JOGO! Todas as suas vidas acabaram.");
                if (painelDerrotaFinal != null) painelDerrotaFinal.SetActive(true); // <-- ATUALIZADO
            }
        }
    }

    private IEnumerator ReiniciarBatalhaAtual()
    {
        yield return new WaitForSeconds(3f);
        // Recarrega a mesma cena sem avançar o indiceBatalhaAtual (tenta a luta de novo!)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --- BOTÕES DAS TELAS DE VITÓRIA E DERROTA --- // <-- NOVO BLOCO
    public void BotaoVoltarAoMenu()
    {
        SceneManager.LoadScene(indiceCenaMenu);
    }

    public void BotaoRecomecarPartida()
    {
        if (sessaoAtual != null)
        {
            sessaoAtual.IniciarNovaRun(sessaoAtual.deckEscolhido);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --- SISTEMA DE TURNOS ---
    public void BotaoPassarTurno()
    {
        // Se o jogo acabou ou não for seu turno, o botão não faz nada
        if (turnoDoJogador && !jogoFinalizado)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.TocarSino();
            StartCoroutine(RotinaDePassagemDeTurno());
        }
    }

    private IEnumerator RotinaDePassagemDeTurno()
    {
        turnoDoJogador = false;
        AtualizarIndicadorDeTurno(); // Apaga o crânio do jogador e acende o do inimigo

        // 1. Jogador ataca
        TestPlayerCombat();
        yield return new WaitForSeconds(1.5f);
        if (jogoFinalizado) yield break;

        // 2. Inimigo ataca
        TestEnemyCombat();
        yield return new WaitForSeconds(1.5f);
        if (jogoFinalizado) yield break;

        // 3. Inimigo joga carta
        if (enemyManager != null) enemyManager.PlayRandomCard();
        yield return new WaitForSeconds(1f);

        IniciarNovoTurnoJogador();
    }

    private void IniciarNovoTurnoJogador()
    {
        turnoAtual++;
        turnoDoJogador = true;
        AtualizarIndicadorDeTurno(); // Apaga o crânio do inimigo e acende o do jogador

        if (manaMaxima < limiteMana) manaMaxima++;
        manaAtual = manaMaxima;

        if (grimorioManager != null) grimorioManager.ResetarCompraDoTurno();

        AtualizarUI();
    }

    // --- COMBATE ---
    public void TestPlayerCombat()
    {
        if (playerSlots.Count == 0) return;

        for (int i = 0; i < playerSlots.Count; i++)
        {
            BoardSlot pSlot = playerSlots[i];
            BoardSlot eSlot = enemySlots[i];

            if (pSlot.isOccupied && pSlot.cardInSlot != null)
            {
                CardBattler attacker = pSlot.cardInSlot.GetComponentInChildren<CardBattler>();
                if (attacker != null && attacker.baseData != null)
                {
                    if (eSlot.isOccupied && eSlot.cardInSlot != null)
                    {
                        CardBattler defender = eSlot.cardInSlot.GetComponentInChildren<CardBattler>();
                        if (defender != null)
                        {
                            defender.TakeDamage(attacker.currentAttack);
                        }
                    }
                    else
                    {
                        // NOVO: Aplica o dano direto na vida do inimigo!
                        CausarDanoAoInimigo(attacker.currentAttack);
                    }
                }
            }
        }
    }

    public void TestEnemyCombat()
    {
        if (enemySlots.Count == 0) return;

        for (int i = 0; i < enemySlots.Count; i++)
        {
            BoardSlot eSlot = enemySlots[i];
            BoardSlot pSlot = playerSlots[i];

            if (eSlot.isOccupied && eSlot.cardInSlot != null)
            {
                CardBattler attacker = eSlot.cardInSlot.GetComponentInChildren<CardBattler>();
                if (attacker != null && attacker.baseData != null)
                {
                    if (pSlot.isOccupied && pSlot.cardInSlot != null)
                    {
                        CardBattler defender = pSlot.cardInSlot.GetComponentInChildren<CardBattler>();
                        if (defender != null)
                        {
                            defender.TakeDamage(attacker.currentAttack);
                        }
                    }
                    else
                    {
                        // NOVO: Aplica o dano direto na vida do jogador!
                        CausarDanoAoJogador(attacker.currentAttack);
                    }
                }
            }
        }
    }
}