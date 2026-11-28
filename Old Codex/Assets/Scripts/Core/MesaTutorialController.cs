using System.Collections.Generic;
using UnityEngine;

public class MesaTutorialController : MonoBehaviour
{
    [Header("Arraste os 4 painéis de tutorial aqui")]
    public List<GameObject> paineisTutorial;

    [Header("Botão Close do canto superior")]
    public GameObject botaoClose;

    // Conecte cada botão da mesa aqui (0 = Sacrifício, 1 = Grimórios, 2 = Mana, 3 = Combate)
    public void AbrirPainel(int indice)
    {
        FecharTodos();

        if (indice >= 0 && indice < paineisTutorial.Count && paineisTutorial[indice] != null)
        {
            paineisTutorial[indice].SetActive(true);
            if (botaoClose != null) botaoClose.SetActive(true);
        }
    }

    // Conecte no botão "Close" do canto superior esquerdo
    public void FecharTodos()
    {
        foreach (GameObject painel in paineisTutorial)
        {
            if (painel != null) painel.SetActive(false);
        }

        if (botaoClose != null) botaoClose.SetActive(false);
    }
}