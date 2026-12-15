
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Painel do inventário")]
    public GameObject painelAnotacoes;

    [Header("Botão de anotações")]
    public GameObject botaoAnotacoes;

    [Header("Textos do inventário")]
    public TMP_Text tituloAnotacoes;
    public TMP_Text textoInformacoes;

    public void AbrirInventario()
    {
        painelAnotacoes.SetActive(true);
        botaoAnotacoes.SetActive(false);

        AtualizarInventario();
    }

    public void FecharInventario()
    {
        painelAnotacoes.SetActive(false);
        botaoAnotacoes.SetActive(true);
    }

    private void AtualizarInventario()
    {
        if (InventoryManager.Instance == null)
        {
            tituloAnotacoes.text = "Minhas anotações";
            textoInformacoes.text = "Nenhuma informação encontrada.";
            return;
        }

        if (InventoryManager.Instance.Informations.Count == 0)
        {
            tituloAnotacoes.text = "Minhas anotações";
            textoInformacoes.text = "Você ainda não descobriu nenhuma informação.";
            return;
        }

        tituloAnotacoes.text = "Minhas anotações";
        textoInformacoes.text = "";

        foreach (InventoryInfo info in InventoryManager.Instance.Informations)
        {
            textoInformacoes.text +=
                info.title + "\n" +
                info.description + "\n\n";
        }
    }
}
