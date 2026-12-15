
using UnityEngine;

public class IntroducaoConfronto : MonoBehaviour
{
    [SerializeField] private GameObject painelIntroducao;
    [SerializeField] private GameObject painelDesafioFinal;

    private void Start()
    {
        painelIntroducao.SetActive(true);
        painelDesafioFinal.SetActive(false);
    }

    public void ComecarConfronto()
    {
        painelIntroducao.SetActive(false);
        painelDesafioFinal.SetActive(true);
    }
}
