using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5.0f;   
    public float jumpForce = 5.0f;   

    private Rigidbody rb;
    private bool isGrounded;         

    void Start()
    {
        
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
       
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        
        Vector3 movement = new Vector3(moveX * moveSpeed, rb.velocity.y, moveZ * moveSpeed);
        rb.velocity = movement;

      
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
           
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false; 
        }
    }

   
    void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    
    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}