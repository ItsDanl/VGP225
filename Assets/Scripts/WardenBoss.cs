using UnityEngine;

[RequireComponent(typeof(EnemyMotor))]
public class WardenBoss : MonoBehaviour
{
    private enum TopState { Combat, Stunned, Roar, Defeated }
    private enum CombatState { Hunt, Lob, WindUp, Charge }

    public int maxHealth = 3;
    public float huntSpeed = 4f;
    public float huntTime = 2.5f;
    public int shotsPerVolley = 3;
    public float shotInterval = 0.5f;
    public float flightTime = 1.2f;
    public float projectileGravity = -20f;
    public float windUpTime = 0.9f;
    public float chargeSpeed = 16f;
    public float maxChargeTime = 1.6f;
    public float stunTime = 3.5f;
    public float roarTime = 1.5f;
    public float enragedMultiplier = 1.35f;
    public float knockback = 14f;
    public LayerMask wallMask = 1;
    public Material projectileMaterial;
    public Material markerMaterial;

    private readonly Color[] combatColors = { new Color(0.55f, 0.1f, 0.1f), new Color(0.9f, 0.4f, 0.1f), Color.white, Color.red };
    private readonly Color purple = new Color(0.6f, 0f, 0.8f);

    private EnemyMotor motor;
    private TopState top;
    private CombatState combat;
    private Vector3 chargeDirection;
    private int health;
    private int shotsFired;
    private float topTimer;
    private float combatTimer;
    private float graceTimer;
    private bool enraged;
    private bool chargeNext;

    private PlayerController Player => motor.Player;
    private float SpeedScale => enraged ? enragedMultiplier : 1f;

    private void Start()
    {
        motor = GetComponent<EnemyMotor>();
        health = maxHealth;
        SetCombat(CombatState.Hunt);
    }

    private void Update()
    {
        if (top == TopState.Defeated) return;

        topTimer += Time.deltaTime;
        graceTimer -= Time.deltaTime;

        if (top == TopState.Combat)
        {
            UpdateCombat();
        }
        else
        {
            motor.Move(Vector3.zero);
            if (top == TopState.Roar) transform.Rotate(0f, 360f * Time.deltaTime, 0f);
            if (topTimer >= (top == TopState.Stunned ? stunTime : roarTime)) ResumeCombat();
        }

        CheckPlayerContact();
    }

    private void UpdateCombat()
    {
        combatTimer += Time.deltaTime;
        Vector3 toPlayer = KinematicSteering.Flatten(Player.transform.position - transform.position);

        if (combat == CombatState.Hunt)
        {
            motor.Move(KinematicSteering.Pursue(transform.position, Player.transform.position, Player.Velocity, huntSpeed * SpeedScale, 1f));

            if (combatTimer >= huntTime / SpeedScale)
            {
                bool charge = chargeNext || toPlayer.magnitude < 4.5f;
                chargeNext = !charge;
                SetCombat(charge ? CombatState.WindUp : CombatState.Lob);
            }
        }
        else if (combat == CombatState.Lob)
        {
            motor.Move(Vector3.zero);
            motor.Face(toPlayer);

            int volley = enraged ? shotsPerVolley + 2 : shotsPerVolley;
            float interval = shotInterval / SpeedScale;
            if (shotsFired < volley && combatTimer >= interval * (shotsFired + 1)) FireProjectile();
            else if (combatTimer >= interval * (volley + 1)) SetCombat(CombatState.Hunt);
        }
        else if (combat == CombatState.WindUp)
        {
            motor.Move(Vector3.zero);
            motor.Face(toPlayer);
            motor.SetColor(Mathf.Repeat(combatTimer * 8f, 1f) > 0.5f ? Color.white : Color.red);

            if (combatTimer >= windUpTime / SpeedScale)
            {
                chargeDirection = toPlayer.normalized;
                SetCombat(CombatState.Charge);
            }
        }
        else
        {
            motor.Move(chargeDirection * chargeSpeed * SpeedScale);

            if (combatTimer > 0.1f && Physics.Raycast(motor.Center, chargeDirection, motor.Controller.radius + 0.4f, wallMask))
            {
                combat = CombatState.Hunt;
                SetTop(TopState.Stunned, Color.yellow);
            }
            else if (combatTimer >= maxChargeTime)
            {
                SetCombat(CombatState.Hunt);
            }
        }
    }

    private void FireProjectile()
    {
        Vector3 target = Player.transform.position + Player.Velocity * flightTime;
        target.y = Player.transform.position.y - Player.Controller.height * 0.5f;

        if (shotsFired > 0)
        {
            Vector2 scatter = Random.insideUnitCircle * 2.5f;
            target += new Vector3(scatter.x, 0f, scatter.y);
        }

        BossProjectile.Launch(motor.Center + Vector3.up * 2f, target, flightTime, projectileGravity, projectileMaterial, markerMaterial);
        shotsFired++;
    }

    private void CheckPlayerContact()
    {
        if (graceTimer > 0f || !motor.TouchingPlayer()) return;

        bool stomp = motor.PlayerLandedOnTop();
        if (stomp && top == TopState.Stunned)
        {
            TakeHit();
            return;
        }

        if (stomp) Player.Bounce(2.5f);
        if (top == TopState.Combat && motor.HurtPlayer(knockback) && combat == CombatState.Charge) SetCombat(CombatState.Hunt);
    }

    private void TakeHit()
    {
        Player.Knockback(Player.transform.position - transform.position, 9f, 0.5f);
        Player.Bounce(2.5f);
        graceTimer = 1.2f;
        health--;

        if (health <= 0) Defeat();
        else if (!enraged && health == 1)
        {
            enraged = true;
            SetTop(TopState.Roar, purple);
        }
        else ResumeCombat();
    }

    private void Defeat()
    {
        top = TopState.Defeated;
        motor.Controller.enabled = false;
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        Time.timeScale = 0f;
    }

    private void SetCombat(CombatState newState)
    {
        combat = newState;
        combatTimer = 0f;
        shotsFired = 0;
        motor.SetColor(combatColors[(int)combat]);
    }

    private void SetTop(TopState newState, Color color)
    {
        top = newState;
        topTimer = 0f;
        motor.SetColor(color);
    }

    private void ResumeCombat()
    {
        top = TopState.Combat;
        SetCombat(combat);
    }

    private void OnGUI()
    {
        if (top == TopState.Defeated)
        {
            PlayerHealth.DrawCenterText("YOU WIN");
            return;
        }

        Rect bar = new Rect(Screen.width / 2f - 200f, 20f, 400f, 20f);
        GUI.color = Color.black;
        GUI.DrawTexture(bar, Texture2D.whiteTexture);
        bar.width *= (float)health / maxHealth;
        GUI.color = enraged ? purple : Color.red;
        GUI.DrawTexture(bar, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
