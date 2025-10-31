using UnityEngine;
using System;

public class BalloonScript : MonoBehaviour
{
    public float speed = 5.0f; // Set player's movement speed.    

    public AudioClip audioClip;
    private AudioSource audioSource;
    private Rigidbody2D rb2d;
    private Vector2 movement;
    private int direction = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();

        // Add an AudioSource component to the GameObject
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioClip; // Assign the clip
        audioSource.playOnAwake = false; // Prevent auto-play
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -13.31) {
            direction = 1;
        }else if(transform.position.x > 13.64)
        {
            direction = -1;
        }

        movement = new Vector2(direction, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pin"))
        {
            //Destroy the collectible
            //Destroy(gameObject);            

            audioSource.Play();

        }

    }

    private void FixedUpdate()
    {
        rb2d.linearVelocity = movement * speed;


    }
}
