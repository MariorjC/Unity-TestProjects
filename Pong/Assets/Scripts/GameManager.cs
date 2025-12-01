using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.VisualScripting;
public class GameManager : MonoBehaviour
{


    public int pontuacaoDoJogador1;
    public int pontuacaoDoJogador2;

    public TMP_Text textoDePontuacao;
    public TMP_Text fimDeJogo;

    public AudioSource somDoGol;

    public GameObject painelPause;

    public Bola bola;
    public Jogadores jogador1;
    public Jogadores jogador2;

    public bool fim = false;


    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        somDoGol.volume = savedVolume;
   
    }

    void Update()
    {
        if (Keyboard.current.rKey.isPressed && painelPause.activeSelf == false)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (Keyboard.current.bKey.isPressed && painelPause.activeSelf == false)
        {
            bola.ResetarBola();
        }

        if (pontuacaoDoJogador1 == 10 || pontuacaoDoJogador2 == 10)
        {
            fimDeJogo.text = "FIM DE JOGO";
            fim = true;
        }

        if (Keyboard.current.escapeKey.isPressed && painelPause.activeSelf == false)
        {
            painelPause.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (Keyboard.current.escapeKey.isPressed && painelPause.activeSelf == true)
        {
            Time.timeScale = 1f;
            painelPause.SetActive(false);
        }
    }

    public void MenuBack()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1f;
    }
   
    public void AumentarPontuacaoDoJogador1()
    {
      

        pontuacaoDoJogador1 += 1;
        AtualizarTextoDePontuacao();

        
    }

    public void AumentarPontuacaoDoJogador2()
    {
       
            pontuacaoDoJogador2 += 1;
            AtualizarTextoDePontuacao();
        
    }


    public void AtualizarTextoDePontuacao()
    {
        textoDePontuacao.text = pontuacaoDoJogador1 + " X " + pontuacaoDoJogador2;

        somDoGol.Play();
    }



}
