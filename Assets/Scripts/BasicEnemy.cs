using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class BasicEnemy : MonoBehaviour
{
    private enum State { Idle, Attack, Cooldown }

    public float wanderSpeed = 2.5f;
    public float wanderRotation = 540f;
    public float chaseSpeed = 6.6f;
    public float detectionRadius = 8f;
    public float loseRadius = 10f;
    public float maxChaseHeight = 1.5f;
    public float slowRadius = 2.5f;
    public float arriveRadius = 0.1f;
    public float timeToTarget = 0.25f;
    public float cooldownTime = 2f;
    public float cooldownSpeed = 4f;
    public float knockback = 7f;
    public float stompBounce = 1.5f;

    private EnemyMotor motor;
    private State state;
    private float orientation;
    private float timer;

    private void Start()
    {
        motor = GetComponent<EnemyMotor>();
        SetState(State.Idle);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        Vector3 player = motor.Player.transform.position;

        if (state == State.Idle)
        {
            if (motor.HitWall) orientation += 180f + Random.Range(-45f, 45f);
            motor.Move(KinematicSteering.Wander(ref orientation, wanderSpeed, wanderRotation));
            if (PlayerInRange(detectionRadius)) SetState(State.Attack);
        }
        else if (state == State.Attack)
        {
            motor.Move(KinematicSteering.SeekAndArrive(transform.position, player, chaseSpeed, slowRadius, arriveRadius, timeToTarget));
            if (!PlayerInRange(loseRadius)) SetState(State.Idle);
        }
        else
        {
            motor.Move(KinematicSteering.Flee(transform.position, player, cooldownSpeed));
            if (timer >= cooldownTime) SetState(State.Idle);
        }

        if (motor.TouchingPlayer() && !motor.StompedByPlayer(stompBounce) && motor.HurtPlayer(knockback))
        {
            SetState(State.Cooldown);
        }
    }

    private bool PlayerInRange(float radius)
    {
        Vector3 toPlayer = motor.Player.transform.position - transform.position;
        return toPlayer.y <= maxChaseHeight && toPlayer.magnitude <= radius;
    }

    private void SetState(State newState)
    {
        state = newState;
        timer = 0f;
        orientation = transform.eulerAngles.y;

        if (state == State.Idle) motor.SetColor(Color.blue);
        else if (state == State.Attack) motor.SetColor(Color.red);
        else motor.SetColor(Color.yellow);
    }
}
