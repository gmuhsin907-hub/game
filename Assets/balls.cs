using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class balls : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float jumpForce = 0.01f;
    [SerializeField] private CharacterController Controller;

    private Vector3 PlayerMovementInput;



    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

        
      //  if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
       // {
         //   rb.MovePosition( transform.position +transform.forward * moveSpeed * Time.fixedDeltaTime);

        //}
          //      if (Keyboard.current != null && Keyboard.current.sKey.isPressed)
        //{
          //  rb.MovePosition(transform.position -transform.forward* moveSpeed * Time.fixedDeltaTime);
        //}
          //      if (Keyboard.current != null && Keyboard.current.aKey.isPressed)
       // {
        //    rb.MovePosition(transform.position + Quaternion.AngleAxis(-90f, Vector3.up) * transform.forward * moveSpeed * Time.fixedDeltaTime);
       // }
        //        if (Keyboard.current != null && Keyboard.current.dKey.isPressed)
        //{
          //  rb.MovePosition(transform.position+ Quaternion.AngleAxis(90f, Vector3.up) *  transform.forward * moveSpeed * Time.fixedDeltaTime);
        //}
        PlayerMovementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        Vector3 MoveVector = transform.TransformDirection(PlayerMovementInput);
        Controller.Move(MoveVector * moveSpeed * Time.deltaTime);


    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {

            Vector3 startPoint = transform.position;
            Vector3 endPoint = startPoint + Vector3.down * 1f;
            Debug.DrawLine(startPoint, endPoint, Color.red);
            if(Physics.Linecast(startPoint, endPoint, out RaycastHit hit))
                {

                    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    
                    //rb.MovePosition(rb.position + Vector3.up * jumpForce * Time.fixedDeltaTime);
                }


        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("aaa");
    }
    
    //sigma
    
    
    
    
    
    
    
    
    
}
