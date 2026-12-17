using UnityEngine;
using UnityEngine.UI;

public class RotateCamera : MonoBehaviour
{
    private float rotationSpeed = 150f;
    private InputSystem_Actions controls;
    private void Awake()
    {
     controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }
    private void Update()
    {
        Vector2 MoveInput = controls.Player.Move.ReadValue<Vector2>();
        float horizontalInput = MoveInput.x;//right/left keys, A/D buttons
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}
