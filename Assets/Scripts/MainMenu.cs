using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;
    }

    private void OnGUI()
    {
        GUIStyle title = new GUIStyle(GUI.skin.label) { fontSize = 48, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 24 };
        float x = Screen.width / 2f - 150f;
        float y = Screen.height * 0.4f;

        GUI.Label(new Rect(0, Screen.height * 0.15f, Screen.width, 80), "WARDEN'S ARENA", title);

        if (GUI.Button(new Rect(x, y, 300, 60), "Platformer Level", button)) SceneManager.LoadScene("A2_Level");
        if (GUI.Button(new Rect(x, y + 80, 300, 60), "Boss Arena", button)) SceneManager.LoadScene("A3_BossArena");
        if (GUI.Button(new Rect(x, y + 160, 300, 60), "Quit", button)) Application.Quit();
    }
}
