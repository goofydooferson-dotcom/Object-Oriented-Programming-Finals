using UnityEngine;

// DECREASES the player's health. It chases the player, and after a hit
// it jumps to a random place far away.
public class Enemy : MonoBehaviour
{
    [SerializeField] private int damage = 20;
    [SerializeField] private float speed = 2.5f;

    private Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    void Update()
    {
        // Stop chasing when the game is over
        if (player == null || !player.IsPlaying)
        {
            return;
        }

        // Move a little bit toward the player every frame
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Player hitPlayer = other.GetComponent<Player>();

        if (hitPlayer != null && hitPlayer.IsPlaying)
        {
            hitPlayer.TakeDamage(damage);
            MoveAwayFrom(hitPlayer.transform.position);
        }
    }

    // Jump to a random place that is at least 6 units away from the player
    private void MoveAwayFrom(Vector3 playerPos)
    {
        Vector3 newPos;
        do
        {
            newPos = new Vector3(Random.Range(-9f, 9f), 0.5f, Random.Range(-9f, 9f));
        }
        while (Vector3.Distance(newPos, playerPos) < 6f);

        transform.position = newPos;
    }
}
