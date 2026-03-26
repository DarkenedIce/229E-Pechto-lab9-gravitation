using UnityEngine;
using UnityEngine.InputSystem;

public class MagnusEffect : MonoBehaviour
{
    public Vector3 kickPower;
    public float spinAmount = 1.0f;
    public float magnusStr = 0.5f;

    private bool isShoot = false;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isShoot)
        {
            isShoot = true;
            rb.AddRelativeForce(kickPower, ForceMode.Impulse);
            rb.AddTorque(Vector3.up * spinAmount);
        }
    }
    private void FixedUpdate()
    {
        if (!isShoot) return;
        Vector3 velocity = rb.linearVelocity;
        Vector3 spin = rb.angularVelocity;

        Vector3 magnusForce = Vector3.Cross(spin, velocity);
        magnusForce *= magnusStr;
        rb.AddForce(magnusForce);
    }
}
