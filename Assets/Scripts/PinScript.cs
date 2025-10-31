using UnityEngine;

public class PinScript : MonoBehaviour
{
    public float speed = 5.0f; // Set player's movement speed.    

    private Rigidbody2D rb2d;
    private Vector2 movement;
    private int direction = 1;

    private AudioSource audioSource;
    public AudioClip audioClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add an AudioSource component to the GameObject
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip; // Assign the clip
        audioSource.playOnAwake = false; // Prevent auto-play

        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {


        movement = new Vector2(0, direction);


    }



    private void FixedUpdate()
    {
        rb2d.linearVelocity = movement * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("balloon"))
        {
            audioSource.Play();
        }

    }
}
