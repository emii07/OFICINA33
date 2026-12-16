
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("Painel do inventário")]
    public GameObject painelAnotacoes;

    [Header("Botão de anotações")]
    public GameObject botaoAnotacoes;

    [Header("Textos do inventário")]
    public TMP_Text tituloAnotacoes;
    public TMP_Text textoInformacoes;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        botaoAnotacoes.SetActive(true);
    }

    public void AbrirInventario()
    {
        painelAnotacoes.SetActive(true);

        // Coloca o painel na frente dos outros elementos da interface
        painelAnotacoes.transform.SetAsLastSibling();

        AtualizarInventario();
    }

    public void FecharInventario()
    {
        painelAnotacoes.SetActive(false);
    }

    public void MostrarBotaoAnotacoes(bool mostrar)
    {
        botaoAnotacoes.SetActive(mostrar);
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
