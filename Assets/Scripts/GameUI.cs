using UnityEngine;

// Shows the health, score and messages on the screen.
// It only READS the Player's properties, it changes nothing.
public class GameUI : MonoBehaviour
{
    private Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    void OnGUI()
    {
        if (player == null)
        {
            return;
        }

        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 400, 40), "Health: " + player.Health);
        GUI.Label(new Rect(20, 60, 400, 40), "Apples: " + player.Apples + " / " + player.ApplesToWin);
        GUI.Label(new Rect(20, 100, 400, 40), "Grabs (Space): " + player.GrabsLeft);

        if (!player.IsAlive)
        {
            GUI.Label(new Rect(20, 160, 600, 40), "GAME OVER - press R to restart");
        }
        else if (player.HasWon)
        {
            GUI.Label(new Rect(20, 160, 600, 40), "YOU WIN! - press R to play again");
        }
    }
}
