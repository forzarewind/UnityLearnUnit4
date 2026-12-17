using UnityEngine;

public class PlayerContoller : MonoBehaviour
{
    private float rotationSpeed = 150f;
    private InputSystem_Actions controls;
    private Rigidbody PlayerRB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        controls = new InputSystem_Actions();
        PlayerRB = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }
    private void Update()
    {
        Vector2 MoveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = MoveInput.x;//right/left keys, A/D buttons
        transform.Rotate(Vector3.up, forwardInput * rotationSpeed * Time.deltaTime);
    }
}
