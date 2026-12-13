using UnityEngine;

// INCREASES the player's health when the player touches it, then disappears.
public class Pickup : MonoBehaviour
{
    [SerializeField] private string itemName = "Apple";
    [SerializeField] private int points = 15;

    // Object made from my data class
    private Collectible item;

    void Start()
    {
        item = new Collectible(itemName, points);
    }

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            Debug.Log("Picked up " + item.Name);
            player.Heal(item.Points);
            Destroy(gameObject);
        }
    }
}
