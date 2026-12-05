using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMotor : MonoBehaviour
{
    public static readonly List<EnemyMotor> All = new List<EnemyMotor>();

    public float gravity = -25f;
    public float turnSpeed = 540f;

    public CharacterController Controller { get; private set; }
    public PlayerController Player { get; private set; }
    public bool HitWall { get; private set; }
    public Vector3 Center => transform.position + Controller.center;

    private PlayerHealth playerHealth;
    private Renderer body;
    private float verticalVelocity;

    private void Awake()
    {
        Controller = GetComponent<CharacterController>();
        body = GetComponentInChildren<Renderer>();
        Player = FindFirstObjectByType<PlayerController>();
        playerHealth = Player.GetComponent<PlayerHealth>();
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    public void Move(Vector3 velocity)
    {
        velocity.y = 0f;
        if (Controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;

        CollisionFlags flags = Controller.Move((velocity + Vector3.up * verticalVelocity) * Time.deltaTime);
        HitWall = (flags & CollisionFlags.Sides) != 0;

        if (velocity.sqrMagnitude > 0.01f) Face(velocity);
        if (transform.position.y < -20f) Destroy(gameObject);
    }

    public void Face(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
    }

    public void Jump(float height)
    {
        if (Controller.isGrounded) verticalVelocity = Mathf.Sqrt(2f * height * -gravity);
    }

    public void SetColor(Color color)
    {
        body.material.color = color;
    }

    public bool Touching(CharacterController other, float skin = 0.1f)
    {
        Vector3 offset = other.transform.position + other.center - Center;
        float horizontal = new Vector2(offset.x, offset.z).magnitude;
        return horizontal < Controller.radius + other.radius + skin
            && Mathf.Abs(offset.y) < (Controller.height + other.height) * 0.5f + skin;
    }

    public bool TouchingPlayer() => Touching(Player.Controller);

    public bool PlayerLandedOnTop()
    {
        float playerFeet = Player.transform.position.y + Player.Controller.center.y - Player.Controller.height * 0.5f;
        return playerFeet >= Center.y && Player.VerticalVelocity <= 0.5f;
    }

    public bool StompedByPlayer(float bounceHeight)
    {
        if (!PlayerLandedOnTop()) return false;
        Player.Bounce(bounceHeight);
        Destroy(gameObject);
        return true;
    }

    public bool HurtPlayer(float knockback)
    {
        return playerHealth.TakeDamage(1, Player.transform.position - transform.position, knockback);
    }
}
