using UnityEngine;

// DECREASES the player's health when the player touches it.
public class Enemy : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
