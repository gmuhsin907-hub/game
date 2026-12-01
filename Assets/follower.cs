using UnityEngine;
using UnityEngine.InputSystem;

public class follower : MonoBehaviour
{

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -5);

    [SerializeField] private float mouseSensitivity = 0.01f;

    private float yaw;
    private float pitch;
    private void LateUpdate()
    {
        if (target == null)
            return;

        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + orbitRotation * offset;
        transform.LookAt(target.position);
        Vector3 angles = target.eulerAngles;
        angles.y = transform.eulerAngles.y;
        target.eulerAngles = angles;
        
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -30f, 40f);
        //Debug.Log(pitch);
    }
}
