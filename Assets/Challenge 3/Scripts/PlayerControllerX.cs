using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public bool GameOver;

    public float FloatForce;
    private float gravityModifier = 1.5f;
    private float bounceHeight = 10;
    private Rigidbody playerRb;

    public InputAction FloatAction;

    public ParticleSystem ExplosionParticle;
    public ParticleSystem FireworksParticle;

    private AudioSource playerAudio;
    public AudioClip MoneySound;
    public AudioClip ExplodeSound;
    public AudioClip BounceSound;

    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        
        Physics.gravity *= gravityModifier;
        playerAudio = GetComponent<AudioSource>();
        FloatAction.Enable();

        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);

    }

    // Update is called once per frame
    void Update()
    {
        // While space is pressed and player is low enough, float up
        if (FloatAction.IsPressed() && !GameOver)
        {
            playerRb.AddForce(Vector3.up * FloatForce);
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            ExplosionParticle.Play();
            playerAudio.PlayOneShot(ExplodeSound, 1.0f);
            GameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        } 

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            FireworksParticle.Play();
            playerAudio.PlayOneShot(MoneySound, 1.0f);
            Destroy(other.gameObject);

        }

        // if player collides with ground, bounces player back up and plays audio
        else if (other.gameObject.CompareTag("Ground"))
        {
            playerAudio.PlayOneShot(BounceSound, 1.0f);
            playerRb.AddForce(Vector3.up * bounceHeight, ForceMode.Impulse);
        }

    }

}
