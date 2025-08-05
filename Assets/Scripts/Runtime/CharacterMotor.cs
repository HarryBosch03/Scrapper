using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CharacterMotor : MonoBehaviour
{
    public float acceleration;
    public float maxSpeed;
    public float rotationSpring;
    public float rotationDamping;

    public int brakeTimer;
    
    [HideInInspector] public Vector3 moveDirection;
    [HideInInspector] public bool brake;
    [HideInInspector] public Quaternion targetRotation = Quaternion.identity;

    public Rigidbody Body { get; private set; }

    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private void Rotate()
    {
        (targetRotation * Quaternion.Inverse(Body.rotation)).ToAngleAxis(out var diffAngle, out var diffAxis);

        var torque = diffAxis * (diffAngle * rotationSpring) - Body.angularVelocity * rotationDamping;
        Body.angularVelocity += torque * Time.deltaTime;

        targetRotation.Normalize();
    }

    private void Move()
    {
        if (brake) brakeTimer = 5;
        else if (brakeTimer > 0) brakeTimer--;
        
        if (brakeTimer > 0)
        {
            Body.linearVelocity = Vector3.MoveTowards(Body.linearVelocity, Vector3.zero, acceleration * Time.deltaTime);
        }
        else
        {
            Body.linearVelocity += Vector3.ClampMagnitude(moveDirection, 1f) * (acceleration * Time.deltaTime);

            if (Body.linearVelocity.magnitude > maxSpeed)
            {
                Body.linearVelocity = Vector3.MoveTowards(Body.linearVelocity,
                    Body.linearVelocity.normalized * maxSpeed, acceleration * Time.deltaTime);
            }
        }
    }
}