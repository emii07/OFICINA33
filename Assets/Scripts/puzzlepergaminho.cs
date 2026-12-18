using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PuzzlePergaminho : MonoBehaviour
{
    public static PuzzlePergaminho Instancia;

    [Header("Peças do Pergaminho (caso use arrastar)")]
    [SerializeField] private PecaArrastavel[] pecas;

    [Header("Tiras por Clique")]
    [SerializeField] private int totalTirasNecessarias = 3;
    private HashSet<int> tirasClicadas = new HashSet<int>();

    [Header("Mensagem de Sucesso no Painel")]
    [Tooltip("Arraste aqui o TextMeshPro/GameObject de 'Pergaminho Restaurado'")]
    [SerializeField] private GameObject mensagemPergaminhoConcluido;

    [Header("Painéis de UI")]
    [SerializeField] private GameObject painelPergaminho;
    [SerializeField] private GameObject painelFragmento1;

    [Header("Configurações e Próxima Fase")]
    [SerializeField] private float tempoExibicaoFragmento = 4f;
    [Tooltip("Nome exato da próxima cena no Build Settings (deixe vazio se não quiser trocar de cena)")]
    [SerializeField] private string nomeProximaCena = "";

    private bool puzzleConcluido = false;

    private void Awake()
    {
        Instancia = this;
    }

    private void Start()
    {
        if (mensagemPergaminhoConcluido != null)
        {
            mensagemPergaminhoConcluido.SetActive(false);
        }

        if (painelFragmento1 != null)
        {
            painelFragmento1.SetActive(false);
        }
    }

    // Função que os botões 'tira 1', 'tira 2', 'tira 3' estão procurando no On Click ()
    public void ClicarTira(int numeroTira)
    {
        if (puzzleConcluido) return;

        tirasClicadas.Add(numeroTira);
        Debug.Log("Tira " + numeroTira + " clicada! Total: " + tirasClicadas.Count + "/" + totalTirasNecessarias);

        if (tirasClicadas.Count >= totalTirasNecessarias)
        {
            ConcluirPuzzle();
        }
    }

    public void VerificarVitoriaGeral()
    {
        if (puzzleConcluido) return;

        foreach (var peca in pecas)
        {
            if (peca != null && !peca.EstaEncaixada)
            {
                return;
            }
        }

        ConcluirPuzzle();
    }

    private void ConcluirPuzzle()
    {
        puzzleConcluido = true;

        if (mensagemPergaminhoConcluido != null)
        {
            mensagemPergaminhoConcluido.SetActive(true);
        }

        if (GerenciadorDeSons.Instance != null)
        {
            GerenciadorDeSons.Instance.TocarSomRespostaCorreta();
        }

        if (painelPergaminho != null)
        {
            painelPergaminho.SetActive(false);
        }

        if (painelFragmento1 != null)
        {
            painelFragmento1.SetActive(true);
            Invoke(nameof(EsconderFragmento1), tempoExibicaoFragmento);
        }
        else if (!string.IsNullOrEmpty(nomeProximaCena))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nomeProximaCena);
        }

        Debug.Log("Pergaminho concluído com sucesso!");
    }

    public void ClicarBotaoSair()
    {
        if (mensagemPergaminhoConcluido != null)
        {
            mensagemPergaminhoConcluido.SetActive(false);
        }

        if (painelPergaminho != null)
        {
            painelPergaminho.SetActive(false);
        }

        if (puzzleConcluido && painelFragmento1 != null)
        {
            painelFragmento1.SetActive(true);
            Invoke(nameof(EsconderFragmento1), tempoExibicaoFragmento);
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void EsconderFragmento1()
    {
        if (painelFragmento1 != null)
        {
            painelFragmento1.SetActive(false);
        }

        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nomeProximaCena))
        {
            SceneManager.LoadScene(nomeProximaCena);
        }
    }
}