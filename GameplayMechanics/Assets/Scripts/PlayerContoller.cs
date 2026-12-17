using UnityEngine;

public class PlayerContoller : MonoBehaviour
{
    public float PlayerSpeed = 300f;
    private InputSystem_Actions controls;
    private Rigidbody PlayerRb;
    private GameObject focalPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        controls = new InputSystem_Actions();
        PlayerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("FocalPoint");
    }

    private void OnEnable()
    {
        controls.Player.Enable();
       
    }
    private void Update()
    {
        Vector2 MoveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = MoveInput.y;
        PlayerRb.AddForce(focalPoint.transform.forward * forwardInput * PlayerSpeed * Time.deltaTime);
    }
}
