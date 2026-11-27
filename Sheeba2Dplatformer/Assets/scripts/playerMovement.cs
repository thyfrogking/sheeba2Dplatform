using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerMovement : MonoBehaviour
{
    public float MovementSpeed = 10.0f;
    public float JumpSpeed = 5.0f;
    public float MaxHealth = 3;
    public float Health;
    public float collectables;
    public float startingcollectables = 0;
    
    
    
    
    public float groundradiuscheck;
    public Transform groundchecker;
    public LayerMask groundlayer;
    private bool isGrounded;


    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Health = MaxHealth;

        collectables = startingcollectables;
    }

  
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * MovementSpeed, rb.linearVelocity.y);



        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpSpeed);
        }


        if (Health <= 0)
        {
            SceneManager.LoadScene("main menu");
        }


        if (collectables == 30)
        {
            SceneManager.LoadScene("main menu");
        }

    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundchecker.position, groundradiuscheck, groundlayer);
    }
}
