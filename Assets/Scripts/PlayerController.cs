using System.Runtime.CompilerServices;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    private bool isGrounded = true;
    private Rigidbody rb;

    private float horizontal;
    private float vertical;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log("Game Strat");
    }

    // Update is called once per frame
    void Update()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();

        if(gameManager.gameOver == false)
        {

         horizontal = Input.GetAxis("Horizontal");
        
         vertical = Input.GetAxis("Vertical");
        
        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
        
    
        }
        else
            {
                horizontal = 0;
                vertical = 0;

            }

       

     }
      void FixedUpdate()
        {
            Vector3 move = new Vector3(horizontal, 0, vertical);
            move = Vector3.ClampMagnitude(move, 1f);
            Vector3 newVelocity = new Vector3(
                move.x * speed,
                rb.linearVelocity.y,
                move.z * speed
            );

            rb.linearVelocity = newVelocity;
        }
    private void OnCollisionEnter(Collision collision)
        {
            if(collision.gameObject.CompareTag("Ground"))
            {
                isGrounded = true;
            }
        }
}
