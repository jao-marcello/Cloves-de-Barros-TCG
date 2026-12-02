using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RewardManager : MonoBehaviour
{
    [Header("Referências")]
    public SessaoAtualSO sessaoAtual;
    public GameObject painelRecompensa; // Um Panel na UI que começa desativado

    [Header("Slots Visuais das 3 Opções")]
    public List<CardDisplay> displaysOpcoes; // Arraste 3 prefabs de carta 2D colocados dentro do painel

    private List<CartaSO> cartasSorteadas = new List<CartaSO>();

    public void AbrirTelaDeRecompensa()
    {
        painelRecompensa.SetActive(true);
        cartasSorteadas.Clear();
        if (AudioManager.Instance != null) AudioManager.Instance.TocarMusicaRecompensa();

        // Cria uma cópia temporária do pool para não sortear cartas repetidas na mesma tela
        List<CartaSO> poolDisponivel = new List<CartaSO>(sessaoAtual.poolDeRecompensas);

        for (int i = 0; i < 3; i++)
        {
            if (poolDisponivel.Count > 0 && i < displaysOpcoes.Count)
            {
                int rand = Random.Range(0, poolDisponivel.Count);
                CartaSO escolhida = poolDisponivel[rand];
                poolDisponivel.RemoveAt(rand);

                cartasSorteadas.Add(escolhida);
                displaysOpcoes[i].CarregarCarta(escolhida);
            }
        }
    }

    // Conecte esta função nos 3 botões (passando 0 para o primeiro botão, 1 para o segundo, 2 para o terceiro)
    public void SelecionarRecompensa(int indiceOpcao)
    {
        if (indiceOpcao < cartasSorteadas.Count)
        {
            CartaSO cartaGanha = cartasSorteadas[indiceOpcao];
            
            // Adiciona a carta definitivamente ao deck desta Run!
            sessaoAtual.deckAtualDaRun.Add(cartaGanha);
            Debug.Log($"Carta {cartaGanha.nome} adicionada ao grimório da Run!");

            // Avança para o próximo encontro e recarrega a cena de batalha
            sessaoAtual.indiceBatalhaAtual++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}