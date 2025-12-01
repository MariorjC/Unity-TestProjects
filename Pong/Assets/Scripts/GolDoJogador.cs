using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class GolDoJogador : MonoBehaviour
{
    public bool Gol1;
    public bool Gol2;

    public GameManager gameManager;

    public Bola bola;
 
    
  
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (gameManager.fim == false)
        {
            if (Gol1 == true)
            {
                if (other.gameObject.CompareTag("Bolinha"))
                {
                    int velocidade = PlayerPrefs.GetInt("VelocidadeBola", 5);

                    bola.velocidadeDaBola = velocidade;
                   
                    gameManager.AumentarPontuacaoDoJogador2();

                    bola.ResetarBolaDelay(0.5f);

                   
                  
                }
            }
            else if (Gol2 == true)
            {
                if (other.gameObject.CompareTag("Bolinha"))
                {
                     int velocidade = PlayerPrefs.GetInt("VelocidadeBola", 5);

                     bola.velocidadeDaBola = velocidade;
                   
                    gameManager.AumentarPontuacaoDoJogador1();

                    bola.ResetarBolaDelay(0.5f);

                    

                }
            }
        }

    }



}
