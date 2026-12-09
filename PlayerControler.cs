using UnityEngine;

public class PlayerControler : MonoBehaviour
{

    private Rigidbody2D rd;

    public float speed = 5f;
    public float jumpForce = 7f;
    private bool isGrounded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rd = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {

        float move = Input.GetAxis("Horizontal");

        rd.linearVelocity = new Vector2(move * speed, rd.linearVelocity.y);


        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) {

            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        
            isGrounded = false;

        }

        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Ground")) { 
        
            isGrounded = true;
        
        }

    }
}
