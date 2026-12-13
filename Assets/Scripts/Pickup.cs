using UnityEngine;

// INCREASES the player's health and score when the player touches it.
// Then it moves to a new random place, so there is always an apple to get.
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

        if (player != null && player.IsPlaying)
        {
            Debug.Log("Picked up " + item.Name);
            player.Heal(item.Points);
            player.AddApple();
            MoveToRandomPlace();
        }
    }

    private void MoveToRandomPlace()
    {
        transform.position = new Vector3(Random.Range(-9f, 9f), 0.5f, Random.Range(-9f, 9f));
    }
}
