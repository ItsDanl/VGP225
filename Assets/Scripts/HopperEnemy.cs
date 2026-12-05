using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class HopperEnemy : MonoBehaviour
{
    private enum State { Idle, WindUp, Leap, Recover }

    public float detectionRadius = 10f;
    public float maxTargetHeight = 2f;
    public float windUpTime = 0.7f;
    public float recoverTime = 1.2f;
    public float leapHeight = 2.5f;
    public float maxLeapSpeed = 14f;
    public float knockback = 9f;
    public float stompBounce = 2f;

    private readonly Color orange = new Color(1f, 0.55f, 0.1f);

    private EnemyMotor motor;
    private State state;
    private Vector3 leapVelocity;
    private float timer;
    private bool airborne;

    private void Start()
    {
        motor = GetComponent<EnemyMotor>();
        SetState(State.Idle);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        Vector3 toPlayer = motor.Player.transform.position - transform.position;

        if (state == State.Idle)
        {
            motor.Move(Vector3.zero);
            if (toPlayer.y <= maxTargetHeight && toPlayer.magnitude <= detectionRadius) SetState(State.WindUp);
        }
        else if (state == State.WindUp)
        {
            motor.Move(Vector3.zero);
            motor.Face(toPlayer);
            motor.SetColor(Mathf.Repeat(timer * 8f, 1f) > 0.5f ? Color.white : orange);
            if (timer >= windUpTime) Leap();
        }
        else if (state == State.Leap)
        {
            motor.Move(leapVelocity);
            if (!motor.Controller.isGrounded) airborne = true;
            else if (airborne || timer > 3f) SetState(State.Recover);
        }
        else
        {
            motor.Move(Vector3.zero);
            if (timer >= recoverTime) SetState(State.Idle);
        }

        if (motor.TouchingPlayer() && !motor.StompedByPlayer(stompBounce) && state != State.Recover)
        {
            motor.HurtPlayer(knockback);
        }
    }

    private void Leap()
    {
        float airTime = 2f * Mathf.Sqrt(2f * leapHeight / -motor.gravity);
        Vector3 target = motor.Player.transform.position + motor.Player.Velocity * airTime;
        float speed = Mathf.Min(KinematicSteering.Flatten(target - transform.position).magnitude / airTime, maxLeapSpeed);

        leapVelocity = KinematicSteering.Seek(transform.position, target, speed);
        motor.Jump(leapHeight);
        airborne = false;
        SetState(State.Leap);
    }

    private void SetState(State newState)
    {
        state = newState;
        timer = 0f;

        if (state == State.Idle) motor.SetColor(orange);
        else if (state == State.Leap) motor.SetColor(Color.red);
        else if (state == State.Recover) motor.SetColor(Color.gray);
    }
}
