using UnityEngine;
public class ExcavatorController : MonoBehaviour
{
    public float moveSpeed = 30f;
    public float rotateSpeed = 80f;
    public AudioSource motorSesi;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
        rb.linearDamping = 5f;
        rb.angularDamping = 10f;
    }
    void FixedUpdate()
    {
        float move = Input.GetAxis("Vertical");
        float rotate = Input.GetAxis("Horizontal");
        if (move != 0 || rotate != 0)
        {
            if (motorSesi != null && !motorSesi.isPlaying)
                motorSesi.Play();
        }
        else
        {
            if (motorSesi != null && motorSesi.isPlaying)
                motorSesi.Stop();
        }
        if (move != 0)
        {
            Vector3 velocity = transform.forward * move * moveSpeed;
            velocity.y = rb.linearVelocity.y;
            rb.linearVelocity = velocity;
        }
        else
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.x = 0;
            velocity.z = 0;
            rb.linearVelocity = velocity;
        }
        float turn = rotate * rotateSpeed * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0f, turn, 0f);
        rb.MoveRotation(rb.rotation * deltaRotation);
    }
    public void MotorSesiniDurdur()
    {
        if (motorSesi != null)
            motorSesi.Stop();
    }
}