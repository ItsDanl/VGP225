using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float blastRadius = 2f;
    public float knockback = 10f;

    private Vector3 velocity;
    private float gravity;
    private float groundHeight;
    private GameObject marker;
    private PlayerController player;

    public static void Launch(Vector3 start, Vector3 target, float flightTime, float gravity, Material ballMaterial, Material markerMaterial)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(ball.GetComponent<Collider>());
        ball.transform.position = start;
        ball.transform.localScale = Vector3.one * 0.8f;
        ball.GetComponent<Renderer>().sharedMaterial = ballMaterial;

        BossProjectile projectile = ball.AddComponent<BossProjectile>();
        projectile.gravity = gravity;
        projectile.groundHeight = target.y;
        projectile.velocity = LaunchVelocity(start, target, flightTime, gravity);

        projectile.marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(projectile.marker.GetComponent<Collider>());
        projectile.marker.transform.position = target + Vector3.up * 0.03f;
        projectile.marker.transform.localScale = new Vector3(projectile.blastRadius * 2f, 0.02f, projectile.blastRadius * 2f);
        projectile.marker.GetComponent<Renderer>().sharedMaterial = markerMaterial;
    }

    public static Vector3 LaunchVelocity(Vector3 start, Vector3 target, float time, float gravity)
    {
        Vector3 displacement = target - start;
        Vector3 velocity = displacement / time;
        velocity.y = (displacement.y - 0.5f * gravity * time * time) / time;
        return velocity;
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    private void Update()
    {
        velocity.y += gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;

        bool hitPlayer = Vector3.Distance(transform.position, player.transform.position) < 0.9f;
        bool hitGround = transform.position.y <= groundHeight && velocity.y < 0f;
        if (hitPlayer || hitGround) Explode();
    }

    private void Explode()
    {
        Vector3 toPlayer = KinematicSteering.Flatten(player.transform.position - transform.position);
        if (toPlayer.magnitude <= blastRadius)
        {
            player.GetComponent<PlayerHealth>().TakeDamage(1, toPlayer, knockback);
        }

        Destroy(marker);
        Destroy(gameObject);
    }
}
