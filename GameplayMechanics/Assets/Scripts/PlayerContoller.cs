using System.Collections;
using UnityEngine;

public class PlayerContoller : MonoBehaviour
{
    public float PlayerSpeed = 300f;
    private InputSystem_Actions controls;
    private Rigidbody PlayerRb;
    private GameObject focalPoint;
    public bool hasPowerup = false;
    private float powerupStrength = 15.0f;
    public GameObject powerIndicator;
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
        powerIndicator.transform.position = transform.position + new Vector3(0, 0.5f, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp"))
        {
            hasPowerup = true;
            powerIndicator.gameObject.SetActive(true);
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountdownRoutine());
            IEnumerator PowerupCountdownRoutine()
            {
                yield return new WaitForSeconds(7);
                hasPowerup = false;
                powerIndicator.gameObject.SetActive(false);
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Debug.Log("Collided with" + collision.gameObject.name + "with powerup set to" + hasPowerup);
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayfromPlayer = (collision.gameObject.transform.position - transform.position);
            enemyRigidbody.AddForce(awayfromPlayer * powerupStrength, ForceMode.Impulse);
        }
    }
}
