using UnityEngine;
using Unity.Netcode; 

public class Bola : MonoBehaviour 
{


    public float velocidadeDaBola;
    public Rigidbody2D oRigidbody2D;
    public AudioSource somDaBola;

    public GameManager gameManager;
    void Start()
    {
        int savedVelocidadeBola = PlayerPrefs.GetInt("VelocidadeBola", 5);
        velocidadeDaBola = savedVelocidadeBola;

        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        somDaBola.volume = savedVolume;

        oRigidbody2D.linearVelocity = new Vector2(velocidadeDaBola, velocidadeDaBola);

    }

    void Update()
    {
        if (gameManager.fim == true)

        {
            Destroy(gameObject);
        }
    }

    public void ResetarBolaDelay(float delay)
    {
        if (gameManager.fim == false)
        {
            Invoke(nameof(ResetarBola), delay);
        }
    }

    public void ResetarBola()
    {
        if (gameManager.fim == false)
            gameObject.transform.position = Vector2.zero;
    }

    public void AumentarVel()
    {
        if (velocidadeDaBola <= 18)
            velocidadeDaBola += 0.5f;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        AumentarVel();
        somDaBola.Play();
        oRigidbody2D.linearVelocity = oRigidbody2D.linearVelocity.normalized * velocidadeDaBola;

    }
     

}
