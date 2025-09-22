using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacManMove : MonoBehaviour
{
    public float speed ;
    private Vector2 direction = Vector2.zero;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
        rb.velocity = Vector2.zero;
        speed = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) direction = Vector2.up;
        if (Input.GetKeyDown(KeyCode.S)) direction = Vector2.down;
        if (Input.GetKeyDown(KeyCode.A)) direction = Vector2.left;
        if (Input.GetKeyDown(KeyCode.D)) direction = Vector2.right;

        if (direction == Vector2.up) transform.rotation = Quaternion.Euler(0, 0, 90);
        else if (direction == Vector2.down) transform.rotation = Quaternion.Euler(0, 0, -90);
        else if (direction == Vector2.left) transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (direction == Vector2.right) transform.rotation = Quaternion.Euler(0, 0, 0);

        
    }

    private void FixedUpdate()
    {
        rb.velocity = direction * speed;
    }
}
