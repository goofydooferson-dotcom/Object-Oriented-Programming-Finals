using UnityEngine;

// MAIN CHARACTER: the cube the player moves with the keyboard.
public class Player : MonoBehaviour
{
    // Values I set in the Inspector
    [SerializeField] private float speed = 5f;
    [SerializeField] private int maxHealth = 100;

    // PROTECTED VALUE
    private int health;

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

    // Calculated property (get only)
    public bool IsAlive
    {
        get { return health > 0; }
    }

    // Start values (a MonoBehaviour has no constructor)
    void Start()
    {
        Health = maxHealth;
        Debug.Log("Game started. Health: " + Health);
    }

    void Update()
    {
        if (!IsAlive)
        {
            return; // dead players cannot move
        }

        float x = Input.GetAxis("Horizontal"); // A/D or arrow keys
        float z = Input.GetAxis("Vertical");   // W/S or arrow keys

        Vector3 move = new Vector3(x, 0f, z);
        transform.Translate(move * speed * Time.deltaTime);
    }

    // Called by Enemy (decreases health)
    public void TakeDamage(int amount)
    {
        Health = Health - amount;
        Debug.Log("Ouch! Health: " + Health);

        if (!IsAlive)
        {
            Debug.Log("Game Over!");
        }
    }

    // Called by Pickup (increases health)
    public void Heal(int amount)
    {
        Health = Health + amount;
        Debug.Log("Healed! Health: " + Health);
    }

    // Shows the health on the screen
    void OnGUI()
    {
        if (IsAlive)
        {
            GUI.Label(new Rect(10, 10, 300, 30), "Health: " + Health);
        }
        else
        {
            GUI.Label(new Rect(10, 10, 300, 30), "GAME OVER");
        }
    }
}
