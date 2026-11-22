using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NovaSessao", menuName = "TGC/Sessao Atual")]
public class SessaoAtualSO : ScriptableObject
{
    [Header("Configuração da Campanha (Preencher no Inspector)")]
    public List<DeckClassSO> encontrosDaCampanha; // Coloque 5 decks aqui: 0,1,2,3 (Normais) e 4 (Chefe)
    public List<CartaSO> poolDeRecompensas;      // Todas as cartas que podem aparecer como prêmio

    [Header("Estado Dinâmico da Run (Não mexer manualmente)")]
    public DeckClassSO deckEscolhido; // Mantido com o nome original para compatibilidade com os Menus!
    public List<CartaSO> deckAtualDaRun = new List<CartaSO>();
    public int vidasRestantes = 2; 
    public int indiceBatalhaAtual = 0; 

    // Chama isso ao clicar em "Jogar" no Menu Principal
    public void IniciarNovaRun(DeckClassSO deckInicial)
    {
        deckEscolhido = deckInicial;
        deckAtualDaRun = new List<CartaSO>(deckInicial.classCards);
        vidasRestantes = 2;
        indiceBatalhaAtual = 0;
    }

    public DeckClassSO ObterDeckInimigoAtual()
    {
        if (encontrosDaCampanha != null && indiceBatalhaAtual < encontrosDaCampanha.Count)
        {
            return encontrosDaCampanha[indiceBatalhaAtual];
        }
        return null;
    }

    public bool EhBatalhaDeChefe()
    {
        // O último encontro da lista (índice 4, a 5ª luta) é o Chefe
        return indiceBatalhaAtual >= encontrosDaCampanha.Count - 1;
    }
}