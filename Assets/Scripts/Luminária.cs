
using UnityEngine;

public class Luminaria : MonoBehaviour
{
    [Header("Informações do intelectual")]
    [SerializeField] private string nomeIntelectual;

    [TextArea(3, 8)]
    [SerializeField] private string biografia;

    [Header("Informações para o inventário")]
    [SerializeField] private string quemFoi;
    [SerializeField] private string destaque;

    [SerializeField] private ControleLuminarias controleLuminarias;

    [Header("Configuração Especial (Luminária 4)")]
    [SerializeField] private bool ativaBotaoQuestionario = false;
    [SerializeField] private GameObject botaoQuestionario;

    private bool jaFoiAtivada = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Esconde o botão de anotações ao entrar na luminária
            if (InventoryUI.Instance != null)
            {
                InventoryUI.Instance.MostrarBotaoAnotacoes(false);
            }

            if (!jaFoiAtivada)
            {
                jaFoiAtivada = true;

                if (controleLuminarias != null)
                {
                    controleLuminarias.RegistrarLuminaria();
                }
            }

            // Exibe a biografia completa na luminária
            if (BiografiaUI.Instance != null)
            {
                BiografiaUI.Instance.MostrarBiografia(nomeIntelectual, biografia);

                // Salva somente as informações resumidas
                if (InventoryManager.Instance != null)
                {
                    string resumo =
                        "Quem foi? " + quemFoi + "\n" +
                        "Destaque: " + destaque;

                    InventoryManager.Instance.AddInformation(
                        nomeIntelectual,
                        nomeIntelectual,
                        resumo
                    );
                }
            }
            else
            {
                Debug.LogWarning("Aviso: BiografiaUI.Instance não foi encontrado na cena!");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Mostra novamente o botão ao sair da luminária
            if (InventoryUI.Instance != null)
            {
                InventoryUI.Instance.MostrarBotaoAnotacoes(true);
            }

            if (BiografiaUI.Instance != null)
            {
                BiografiaUI.Instance.EsconderBiografia();
            }

            if (ativaBotaoQuestionario && botaoQuestionario != null)
            {
                botaoQuestionario.SetActive(true);
            }
        }
    }
}

