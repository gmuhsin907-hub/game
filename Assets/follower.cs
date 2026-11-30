using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class follower : MonoBehaviour
{

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -5);

    [SerializeField] private float mouseSensitivity = 0.01f;

    private float yaw;
    private float pitch;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void LateUpdate()
    {
        if (target == null){return;}
        

   
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + offset;
        transform.rotation = orbitRotation;
    }

    // Update is called once per frame
    void Update()
    {
                if (Mouse.current == null){return;}
            

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        // Mouse movement changes the X and Y parts of the offset.
        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -30f, 70f);
    }
}
