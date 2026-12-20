using UnityEngine;
using UnityEngine.SceneManagement;

// MAIN CHARACTER: the cube the player moves with the keyboard.
public class Player : MonoBehaviour
{
    // Values I set in the Inspector
    [SerializeField] private float speed = 6f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int applesToWin = 10;
    [SerializeField] private float arenaSize = 9.5f; // how far the player can walk from the center
    [SerializeField] private float grabRange = 3f;   // how close things must be for Grab
    [SerializeField] private int maxGrabs = 3;       // how many times Grab can be used

    // PROTECTED VALUE
    private int health;

    // Score: how many apples the player has eaten
    private int apples;

    // How many grabs are left
    private int grabsLeft;

    // ARRAY of the BASE type: holds every Apple, Enemy and Spike in the scene
    private Interactable[] things;

    // Property with a guard: never below 0, never above maxHealth
    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // Second property with a guard: never below 0, never above maxGrabs.
    // private set: only the Player can change it, everyone can read it.
    public int GrabsLeft
    {
        get { return grabsLeft; }
        private set
        {
            if (value < 0)
            {
                grabsLeft = 0;
            }
            else if (value > maxGrabs)
            {
                GrabsLeft = maxGrabs;
            }
            else
            {
                grabsLeft = value;
            }
        }
    }

    // Read-only from outside: only AddApple() can change it
    public int Apples
    {
        get { return apples; }
    }

    // Calculated properties (get only)
    public bool IsAlive
    {
        get { return health > 0; }
    }

    public bool HasWon
    {
        get { return apples >= applesToWin; }
    }

    public bool IsPlaying
    {
        get { return IsAlive && !HasWon; }
    }

    // Start values (a MonoBehaviour has no constructor)
    void Start()
    {
        Health = maxHealth;
        apples = 0;
        GrabsLeft = maxGrabs;

        // Find every object whose class inherits from Interactable
        things = FindObjectsByType<Interactable>(FindObjectsSortMode.None);
    }

    void Update()
    {
        // R restarts the game by loading the scene again
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (!IsPlaying)
        {
            return; // the game is over, the player cannot move
        }

        float x = Input.GetAxis("Horizontal"); // A/D or arrow keys
        float z = Input.GetAxis("Vertical");   // W/S or arrow keys

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * speed * Time.deltaTime);

        // Keep the player on the ground (cannot walk off the edge)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -arenaSize, arenaSize);
        pos.z = Mathf.Clamp(pos.z, -arenaSize, arenaSize);
        transform.position = pos;

        // Space = Grab
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Grab();
        }
    }

    // GRAB: touch everything near the player at once.
    // The virtual method Apply is called through the array of the base type,
    // so each object runs its own version (Apple heals, Enemy and Spike hurt).
    private void Grab()
    {
        if (GrabsLeft == 0)
        {
            return; // no grabs left
        }

        GrabsLeft = GrabsLeft - 1;

        foreach (Interactable thing in things)
        {
            float distance = Vector3.Distance(transform.position, thing.transform.position);

            if (distance <= grabRange && IsPlaying)
            {
                thing.Apply(this);
            }
        }
    }

    // Called by Enemy and Spike (decreases health).
    // The parameter is the INTERFACE type: anything that is IDamaging can hurt the player.
    public void TakeDamage(IDamaging source)
    {
        Health = Health - source.GetDamage();
        Debug.Log("Health: " + Health);
    }

    // Called by Apple (increases health)
    public void Heal(int amount)
    {
        Health = Health + amount;
        Debug.Log("Health: " + Health);
    }

    // Called by Apple (increases the score)
    public void AddApple()
    {
        apples = apples + 1;
        Debug.Log("Apples: " + apples + " / " + applesToWin);
    }

    // Shows the health, score and messages on the screen
    void OnGUI()
    {
        GUI.skin.label.fontSize = 28;
        GUI.Label(new Rect(20, 20, 400, 40), "Health: " + Health);
        GUI.Label(new Rect(20, 60, 400, 40), "Apples: " + apples + " / " + applesToWin);
        GUI.Label(new Rect(20, 100, 400, 40), "Grabs (Space): " + grabsLeft);

        if (!IsAlive)
        {
            GUI.Label(new Rect(20, 160, 600, 40), "GAME OVER - press R to restart");
        }
        else if (HasWon)
        {
            GUI.Label(new Rect(20, 160, 600, 40), "YOU WIN! - press R to play again");
        }
    }
}
