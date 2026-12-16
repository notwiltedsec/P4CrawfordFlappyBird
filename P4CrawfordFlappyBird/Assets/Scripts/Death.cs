using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Death : MonoBehaviour
{

    private bool isDead = false;
    private Rigidbody2D rb2d;

    private float upforce = 5f;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
        
    {
        if (isDead == false)
        {
            // check if space or click is pressed, so the bird can like actually fly instead of just falling down like a sack of potatoes.
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                // reset the velocity to zero
                rb2d.velocity = Vector2.zero;
                // add force to the bird to make it fly up
                rb2d.AddForce(new Vector2(0, upforce));
            }
        }
        
    }
    
     void OnCollisionEnter2D ()
    {
        // kill that fucking bird.
        isDead = true;
        // That bird isn't going anywhere.
        rb2d.velocity = Vector2.zero;
    }
}

// 
