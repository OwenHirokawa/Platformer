using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    public Transform pointLeft;
    public Transform pointRight;
    public float speed = 4;

    private Transform currentPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        currentPoint = pointRight.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if (currentPoint == pointRight) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);

        if(Vector2.Distance(transform.position, currentPoint.position) < 0.5f)
        {
            if (currentPoint == pointRight)
            {
                currentPoint = pointLeft;
                sprite.flipX = true;
            }
            else
            {
                currentPoint = pointRight;
                sprite.flipX = false;
            }
        }
    }
}
