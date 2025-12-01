using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{

    public GameObject painelOptions;

    public TMP_Dropdown listaVelocidadeBola;
    public Bola bola;

    public Slider volumeSlider;

    private void Start()
    {

   
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        volumeSlider.value = savedVolume;
    }



    public void MudarVelocidadeBola(int index)
    {
        int velocidade = 5;

        switch(index)
        {
            case 0: velocidade = 3; break;
            case 1: velocidade = 5; break;
            case 2: velocidade = 10; break;
        }
        bola.velocidadeDaBola = velocidade;

        PlayerPrefs.SetInt("VelocidadeBola", velocidade);
        PlayerPrefs.Save();

    }



    public void LoadOptions(string option)
    {
        switch (option)
        {

            case "PLAYGAME":
                SceneManager.LoadScene("PongGame");
                break;


            case "OPTIONS":
                painelOptions.SetActive(true);
                break;

            case "BACK":
                painelOptions.SetActive(false);
                break;

            case "QUIT":
                Application.Quit();
                break;

        }

    }

    public void Volume(float value)
    {
        PlayerPrefs.SetFloat("Volume",value);
        PlayerPrefs.Save();

        AudioListener.volume = value;

    }
  
}
