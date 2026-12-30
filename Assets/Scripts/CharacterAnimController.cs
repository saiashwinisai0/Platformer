using UnityEngine;

public class CharacterAnimController : MonoBehaviour
{
    Animator animator;
    Rigidbody2D Rigidbody2D;
    float horizontalInput;
    SpriteRenderer spriteRenderer;
    public float jumpForce = 5f;
    public float speed = 5f;

    bool isGrounded = true;
    int jumpCount = 0;
    int maxJumpCount = 1;

    public AudioClip coinSound;
    public AudioSource audioSource;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //animator = GetComponent<Animator>();
        Rigidbody2D= GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        horizontalInput = Input.GetAxis("Horizontal"); // (-1 to 1)
        spriteRenderer.flipX = horizontalInput < 0;

        //animator.SetFloat("Speed",Mathf.Abs(horizontalInput));

        //transform.Translate(Vector3.right * horizontalInput* Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount<maxJumpCount)
        {
            //animator.SetTrigger("IsJump");
            //transform.Translate(Vector3.up * 50 * Time.deltaTime);
            isGrounded = false;
            jumpCount++;
            Rigidbody2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);        
        }
    }

    private void FixedUpdate()
    {

        Rigidbody2D.linearVelocity = new Vector2(horizontalInput * speed, Rigidbody2D.linearVelocity.y);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
            //isGrounded = true;
        }

       

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("FinishLine"))
        {
            // Handle collision with enemy
            Debug.Log("Collided with FinishLine!");
            UIManager.instance.ShowResultPanel();
        }

        if (collision.gameObject.CompareTag("Coin"))
        {
            // Handle collision with coin
            Debug.Log("Collided with Coin!");
            audioSource.PlayOneShot(coinSound);
            Destroy(collision.gameObject); // Destroy the coin object
            UIManager.instance.UpdateCoinText();
        }
    }
}
