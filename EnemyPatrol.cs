using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Ajustes de Movimiento")]
    public float speed = 7f;
    private bool movingRight = true;

    [Header("Deteccion")]
    public Transform groundCheck;
    public Transform wallCheck; // Recomendado: un punto justo en el frente del enemigo
    public float DistanciaAlSuelo = 1.5f;
    public float DistanciaPared = 0.5f;
    public LayerMask LayerSuelo;

    private Rigidbody2D rigidbody2d;

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rigidbody2d.velocity = new Vector2(movingRight ? speed : -speed, rigidbody2d.velocity.y);

        Vector2 direction = movingRight ? Vector2.right : Vector2.left;
        Vector2 wallOrigin = wallCheck != null ? (Vector2)wallCheck.position : (Vector2)transform.position + direction * 0.5f;

        RaycastHit2D isGroundAhead = Physics2D.Raycast(groundCheck.position, Vector2.down, DistanciaAlSuelo, LayerSuelo);
        RaycastHit2D isWallAhead = Physics2D.Raycast(wallOrigin, direction, DistanciaPared, LayerSuelo);

        bool noGround = isGroundAhead.collider == null;
        bool hitWall = isWallAhead.collider != null;

        if (noGround || hitWall)
        {
            Flip();
        }
    }

    void Flip()
    {
        movingRight = !movingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmos()
    {
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;
        Vector2 wallOrigin = wallCheck != null ? (Vector2)wallCheck.position : (Vector2)transform.position + direction * 0.5f;

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(groundCheck.position, Vector2.down * DistanciaAlSuelo);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawRay(wallOrigin, direction * DistanciaPared);
    }
}
