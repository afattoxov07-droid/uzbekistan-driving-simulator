using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public float motorPower = 1500f;
    public float steeringPower = 100f;
    public float maxSpeed = 25f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.centerOfMass = new Vector3(0f, -0.4f, 0f);
    }

    void FixedUpdate()
    {
        float gas = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");

        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(transform.forward * gas * motorPower, ForceMode.Force);
        }

        if (rb.linearVelocity.magnitude > 0.5f)
        {
            float direction = Mathf.Sign(Vector3.Dot(rb.linearVelocity, transform.forward));
            float turn = steering * steeringPower * direction * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
        }
    }
}
