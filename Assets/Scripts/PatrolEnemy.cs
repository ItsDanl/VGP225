using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class PatrolEnemy : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 7f;
    public float waypointRadius = 0.4f;
    public float slowRadius = 1.5f;
    public float arriveRadius = 0.1f;
    public float timeToTarget = 0.3f;
    public float knockback = 14f;

    private EnemyMotor motor;
    private int index;
    private int direction = 1;
    private float reverseTimer;

    private void Start()
    {
        motor = GetComponent<EnemyMotor>();
        motor.SetColor(new Color(0.6f, 0.2f, 0.9f));
    }

    private void Update()
    {
        reverseTimer -= Time.deltaTime;

        if (KinematicSteering.Flatten(waypoints[index].position - transform.position).magnitude <= waypointRadius) NextWaypoint();
        motor.Move(KinematicSteering.SeekAndArrive(transform.position, waypoints[index].position, speed, slowRadius, arriveRadius, timeToTarget));

        if (reverseTimer <= 0f && TouchingOtherEnemy())
        {
            direction = -direction;
            NextWaypoint();
            reverseTimer = 0.75f;
        }

        if (motor.TouchingPlayer()) motor.HurtPlayer(knockback);
    }

    private void NextWaypoint()
    {
        index = (index + direction + waypoints.Length) % waypoints.Length;
    }

    private bool TouchingOtherEnemy()
    {
        foreach (EnemyMotor other in EnemyMotor.All)
        {
            if (other != motor && motor.Touching(other.Controller, 0.15f)) return true;
        }
        return false;
    }
}
