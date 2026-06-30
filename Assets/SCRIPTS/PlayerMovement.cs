using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private int maxJumps;
    [SerializeField] private LayerMask groundLayer;             
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body;
    private Animator anim;
    private int jumpsLeft;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        jumpsLeft = maxJumps;
        wallJumpCooldown = 1;
        boxCollider = GetComponent <BoxCollider2D>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
    
        // Flip player
        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

            Debug.Log(horizontalInput);
            Debug.Log(wallJumpCooldown);

            

        // Jump + Double Jump
        if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
        {
            Jump();
            jumpsLeft--;
        }

        // Animations
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());
        
        if(wallJumpCooldown > 0.2f)
        {
          body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
          
          if(onWall() && !isGrounded() )
          {
            body.gravityScale = 0;
            body.linearVelocity = Vector2.zero;

          }
          else 
          body.gravityScale = 7;

          if (Input.GetKey(KeyCode.D))
     transform.position += Vector3.right * 5 * Time.deltaTime;        

        }
        
        

    }

    private void Jump()
    {
        if(isGrounded())
        {
         body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
        anim.SetTrigger("jump");
        }
        else if(onWall() && !isGrounded())
        {
          if(horizontalInput == 0)
          {
             body.linearVelocity = new Vector2 (-Mathf.Sign(transform.localScale.x) * 10, 0);
             transform.localScale = new Vector3 (-Mathf.Sign(transform.localScale.x),transform.localScale.y , transform.localScale.z );
          }
          else
           body.linearVelocity = new Vector2 (-Mathf.Sign(transform.localScale.x) * 3, 6);
          wallJumpCooldown = 0;
          
        }

    
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
    
           if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsLeft = maxJumps;
        }
        
     }

    private bool isGrounded()
    {
      RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f , groundLayer );
      return raycastHit.collider != null ;
    
    }
    private bool onWall()
    {
      RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0,new Vector2(transform.localScale. x , 0), 0.1f , wallLayer );
      return raycastHit.collider != null ;
    
    }
    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall() ;
    }
}