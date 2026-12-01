using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DeckSelectionManager : MonoBehaviour
{
    [Header("Dados da Sessão e Decks")]
    public SessaoAtualSO sessaoAtual;
    public List<DeckClassSO> decksDisponiveis;
    public string nomeCenaMenu = "MainMenu";

    [Header("UI de Seleção")]
    public TMP_Dropdown dropdownDecks;        // Arraste o seu Dropdown aqui
    public TextMeshProUGUI nomeDeckText;
    public TextMeshProUGUI descricaoDeckText;

    [Header("Preview 3D das Cartas (Grade 3x3)")]
    public GameObject prefabCarta3D;
    public List<Transform> slotsPreview3D;

    private int indiceAtual = 0;
    private List<GameObject> cartasInstanciadas = new List<GameObject>();

    void Start()
    {
        if (decksDisponiveis != null && decksDisponiveis.Count > 0)
        {
            if (sessaoAtual != null && sessaoAtual.deckEscolhido != null)
            {
                int indexSalvo = decksDisponiveis.IndexOf(sessaoAtual.deckEscolhido);
                if (indexSalvo >= 0) indiceAtual = indexSalvo;
            }

            ConfigurarDropdown();
            ExibirDeck(indiceAtual);
        }
    }

    private void ConfigurarDropdown()
    {
        if (dropdownDecks == null) return;

        dropdownDecks.ClearOptions();
        List<string> nomesDecks = new List<string>();

        foreach (DeckClassSO deck in decksDisponiveis)
        {
            nomesDecks.Add(deck != null ? deck.name : "Grimório");
        }

        dropdownDecks.AddOptions(nomesDecks);
        dropdownDecks.SetValueWithoutNotify(indiceAtual);

        // Garante que o evento de troca esteja conectado via código
        dropdownDecks.onValueChanged.RemoveListener(ExibirDeck);
        dropdownDecks.onValueChanged.AddListener(ExibirDeck);
    }

    public void ProximoDeck()
    {
        if (decksDisponiveis.Count == 0) return;
        indiceAtual = (indiceAtual + 1) % decksDisponiveis.Count;
        ExibirDeck(indiceAtual);
    }

    public void DeckAnterior()
    {
        if (decksDisponiveis.Count == 0) return;
        indiceAtual = (indiceAtual - 1 + decksDisponiveis.Count) % decksDisponiveis.Count;
        ExibirDeck(indiceAtual);
    }

    public void ExibirDeck(int indice)
    {
        if (indice < 0 || indice >= decksDisponiveis.Count) return;

        indiceAtual = indice;
        DeckClassSO deck = decksDisponiveis[indice];

        // Sincroniza o visual do Dropdown caso a troca tenha sido feita por setas
        if (dropdownDecks != null && dropdownDecks.value != indice)
        {
            dropdownDecks.SetValueWithoutNotify(indice);
        }

        if (nomeDeckText != null) nomeDeckText.text = deck.name;
        if (sessaoAtual != null) sessaoAtual.deckEscolhido = deck;

        LimparPreviewAnterior();

        int limite = Mathf.Min(deck.classCards.Count, slotsPreview3D.Count);

        for (int i = 0; i < limite; i++)
        {
            Transform pontoSpawn = slotsPreview3D[i];
            if (pontoSpawn == null) continue;

            GameObject novaCarta = Instantiate(prefabCarta3D, pontoSpawn.position, pontoSpawn.rotation, pontoSpawn);

            CardDisplay display = novaCarta.GetComponentInChildren<CardDisplay>();
            if (display != null)
            {
                display.CarregarCarta(deck.classCards[i]);
            }

            cartasInstanciadas.Add(novaCarta);
        }
    }

    private void LimparPreviewAnterior()
    {
        foreach (GameObject carta in cartasInstanciadas)
        {
            if (carta != null) Destroy(carta);
        }
        cartasInstanciadas.Clear();
    }

    public void ConfirmarEVoltar()
    {
        SceneManager.LoadScene(nomeCenaMenu);
    }
}