using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerController))]
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public float invulnerableTime = 1f;

    public int Health { get; private set; }

    private PlayerController player;
    private Renderer[] renderers;
    private float invulnerableTimer;
    private bool lost;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        renderers = GetComponentsInChildren<Renderer>();
        Health = maxHealth;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) LoadScene(SceneManager.GetActiveScene().buildIndex);
        if (Input.GetKeyDown(KeyCode.Escape)) LoadScene(0);

        if (transform.position.y < -15f) Lose();

        invulnerableTimer -= Time.deltaTime;
        bool visible = invulnerableTimer <= 0f || Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
        foreach (Renderer r in renderers) r.enabled = visible;
    }

    public bool TakeDamage(int amount, Vector3 knockbackDirection, float knockbackForce)
    {
        if (invulnerableTimer > 0f || lost) return false;

        Health -= amount;
        invulnerableTimer = invulnerableTime;
        player.Knockback(knockbackDirection, knockbackForce);

        if (Health <= 0) Lose();
        return true;
    }

    private void LoadScene(int buildIndex)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }

    private void Lose()
    {
        lost = true;
        Health = 0;
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(20, 15, 300, 40), "HP: " + Health + " / " + maxHealth, style);

        if (lost) DrawCenterText("YOU LOSE");
    }

    public static void DrawCenterText(string text)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 60, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text, style);
    }
}
