
using UnityEngine;
using System.Collections.Generic;

public class PlayerScript : MonoBehaviour
{
    public float speed = 5.0f; // Set player's movement speed.
    public float rotationSpeed = 120.0f; // Set player's rotation speed.

    
    private Rigidbody2D rb2d;
    private Vector2 movement;

    public GameObject pinSprite;
    public GameObject[] pinList = new GameObject[3];
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        
        if (Input.GetKeyDown(KeyCode.Space)) {
            Vector2 spawnPosition = (Vector2)transform.position;
            GameObject clone = Instantiate(pinSprite, spawnPosition, Quaternion.Euler(0, 0, 90));
            pinList[0] = clone;   
        }

        /*foreach(GameObject pin in pinList) {
            if (pin.transform.position.X > 13.64) {
                Destroy(pin);
            }
        }*/

        movement = new Vector2(horizontalInput, verticalInput);
    }

    // Handle physics-based movement and rotation.
    private void FixedUpdate()
    {
        rb2d.linearVelocity = movement * speed;


    }
}
