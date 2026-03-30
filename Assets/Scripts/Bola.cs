using UnityEngine;
using UnityEngine.InputSystem;

public class Bola : MonoBehaviour
{
    public InputActionAsset inputActions;
    private InputAction jump;
    private Rigidbody rb;
    private Vector3 origen;
    private Quaternion rotacion;

    Vector3 direccion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origen = transform.position;
        rb = GetComponent<Rigidbody>();
        jump = inputActions.FindAction("Jump");
        rotacion = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(new Vector3(0, 0.25f, 0));
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(new Vector3(0, -0.25f, 0));
        }
        if (jump.IsPressed())
        {
            rb.AddForce(transform.forward, ForceMode.Impulse);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Respawn"))
        {
            transform.position = origen;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.rotation = rotacion;
        }
    }
}
