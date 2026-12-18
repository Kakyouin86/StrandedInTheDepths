using UnityEngine;

/// <summary>
/// Esc quits the game. Kept switched OFF on the Player Rocket prefab: Esc is the pause menu's key (UIPause), and the
/// main menu has its own Quit button. Turned on, Esc would pause AND quit.
/// </summary>
public class QuitApp : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }
}
