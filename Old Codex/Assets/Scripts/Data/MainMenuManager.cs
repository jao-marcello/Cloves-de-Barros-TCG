using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Dados Globais")]
    public SessaoAtualSO sessaoAtual;

    [Header("UI do Menu")]
    public TextMeshProUGUI textoBotaoDeck; // Arraste o Texto que fica DENTRO do botão de Selecionar Deck

    [Header("Navegação")]
    public int indiceDaCenaMenu = 0;
    public int indiceDaCenaBatalha = 1;
    public int indiceDaCenaDeck = 2; // Nome da nova cena que criaremos
    public int indiceDaCenaTutorial = 3; // Nome da nova cena que criaremos
    public int indiceDaConfig = 4; // Nome da nova cena que criaremos

    void Start()
    {
        // Quando o Menu abre, ele checa se o jogador já escolheu um deck lá na outra cena
        if (sessaoAtual != null && sessaoAtual.deckEscolhido != null)
        {
            textoBotaoDeck.text = "Grimorio: " + sessaoAtual.deckEscolhido.name;
        }
        else
        {
            textoBotaoDeck.text = "Escolher Grimorio";
        }
    }

    public void BotaoMenu()
    {
        if (sessaoAtual != null && sessaoAtual.deckEscolhido != null)
        {
            SceneManager.LoadScene(indiceDaCenaMenu);
        }
    }

    // Função para o Botão "Jogar"
    public void BotaoJogar()
    {
        if (sessaoAtual.deckEscolhido != null)
        {
            sessaoAtual.IniciarNovaRun(sessaoAtual.deckEscolhido);
            SceneManager.LoadScene(indiceDaCenaBatalha); // Carrega a cena de batalha
        }
        else
        {
            Debug.LogWarning("O jogador tentou iniciar sem um deck! Vá escolher um primeiro.");
            // Opcional: Você pode fazer o texto piscar em vermelho aqui no futuro
        }
    }

    // Função para o Botão "Selecionar Deck"
    public void BotaoIrParaSelecao()
    {
        SceneManager.LoadScene(indiceDaCenaDeck); // Carrega a cena de seleção de deck
    }

    public void BotaoTutorial()
    {
        if (sessaoAtual != null)
        {
            SceneManager.LoadScene(indiceDaCenaTutorial); // Nome da nova cena que criaremos
        }
    }

    public void BotaoConfig()
    {
        if (sessaoAtual != null)
        {
            SceneManager.LoadScene(indiceDaConfig); // Nome da nova cena que criaremos
        }
    }

    public void BotaoSairDoJogo()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}