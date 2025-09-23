using UnityEngine;

public class ghosts : MonoBehaviour
{
    public float speed = 2f;
    public float chaseDistance = 5f;  
    private Vector2 direction = Vector2.up; 
    private Rigidbody2D rb;
    private Transform pacman;

    
    public LayerMask wallLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        pacman = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Move();
        RotateTowardsDirection();
        CheckChasePacman();
        CheckWallAhead();
    }

    void Move()
    {
        rb.velocity = direction * speed;
    }

    void RotateTowardsDirection()
    {
        if (direction == Vector2.up) transform.rotation = Quaternion.Euler(0, 0, 90);
        else if (direction == Vector2.down) transform.rotation = Quaternion.Euler(0, 0, -90);
        else if (direction == Vector2.left) transform.rotation = Quaternion.Euler(0, 180, 0);
        else if (direction == Vector2.right) transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    void CheckChasePacman()
    {
        if (pacman == null) return;

        float distance = Vector2.Distance(transform.position, pacman.position);
        if (distance <= chaseDistance)
        {
            Vector2 diff = (pacman.position - transform.position).normalized;
            if (Mathf.Abs(diff.x) > Mathf.Abs(diff.y))
                direction = diff.x > 0 ? Vector2.right : Vector2.left;
            else
                direction = diff.y > 0 ? Vector2.up : Vector2.down;
        }
    }

    void CheckWallAhead()
    {
        float distance = 0.6f; // Ghost boyutu kadar
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, wallLayer);
        if (hit.collider != null)
        {
            ChooseRandomDirection();
        }
    }

    void ChooseRandomDirection()
    {
        Vector2[] possibleDirections = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        direction = possibleDirections[Random.Range(0, possibleDirections.Length)];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // PacMan
        {
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.endGame(); // Panel açýlýr, oyun durur
            }
        }
    }

}
