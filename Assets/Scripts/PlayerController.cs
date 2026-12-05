using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 6f;
    public float acceleration = 40f;
    public float jumpHeight = 2.2f;
    public float gravity = -25f;
    public float turnSpeed = 720f;

    public CharacterController Controller { get; private set; }
    public Vector3 Velocity { get; private set; }
    public float VerticalVelocity { get; private set; }

    private float knockbackTimer;

    private void Awake()
    {
        Controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        knockbackTimer -= dt;

        if (knockbackTimer <= 0f)
        {
            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector3 input = Vector3.ClampMagnitude(forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal"), 1f);
            Velocity = Vector3.MoveTowards(Velocity, input * moveSpeed, acceleration * dt);

            if (Controller.isGrounded && Input.GetKeyDown(KeyCode.Space)) Bounce(jumpHeight);

            if (Velocity.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(Velocity), turnSpeed * dt);
            }
        }

        if (Controller.isGrounded && VerticalVelocity < 0f) VerticalVelocity = -2f;
        VerticalVelocity += gravity * dt;

        CollisionFlags flags = Controller.Move((Velocity + Vector3.up * VerticalVelocity) * dt);
        if ((flags & CollisionFlags.Above) != 0 && VerticalVelocity > 0f) VerticalVelocity = 0f;
    }

    public void Bounce(float height)
    {
        VerticalVelocity = Mathf.Sqrt(2f * height * -gravity);
    }

    public void Knockback(Vector3 direction, float force, float duration = 0.25f)
    {
        direction.y = 0f;
        Velocity = direction.normalized * force;
        VerticalVelocity = 4f;
        knockbackTimer = duration;
    }
}
