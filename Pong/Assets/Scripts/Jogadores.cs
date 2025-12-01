using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class Jogadores : MonoBehaviour
{
    Rigidbody2D rb;

    public float velocidadeDoJogador;
    public bool jogador1;
    public bool jogador2;

    public float yMinimo;
    public float yMaximo;

    public GameManager gameManager;


    void Start()
    {
     rb = GetComponent<Rigidbody2D>();


    }

    void Update()
    {
        if(gameManager.fim == false)
        { 

        if (jogador1 == true)
        {
            MovimentoDoJogador1();
        }

        if (jogador2 == true)
        {
            MovimentoDoJogador2();
        }
        }
    }


    public void MovimentoDoJogador1()
    {

        transform.position = new Vector2(transform.position.x, Mathf.Clamp(transform.position.y, yMinimo, yMaximo));

        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector2.up * velocidadeDoJogador * Time.deltaTime);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(Vector2.down * velocidadeDoJogador * Time.deltaTime);
        }
    }

    public void MovimentoDoJogador2()
    {
        transform.position = new Vector2(transform.position.x, Mathf.Clamp(transform.position.y, yMinimo, yMaximo));

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.Translate(Vector2.up * velocidadeDoJogador * Time.deltaTime);
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.Translate(Vector2.down * velocidadeDoJogador * Time.deltaTime);
        }
    }
}
