using UnityEngine;

// CHILD CLASS: decreases health. It also chases the player.
public class Enemy : Interactable
{
    [SerializeField] private float speed = 2.5f;

    void Update()
    {
        // Stop chasing when the game is over
        if (target == null || !target.IsPlaying)
        {
            return;
        }

        // Move a little bit toward the player every frame
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
    }

    // From the abstract method in Interactable
    protected override string GetMessage()
    {
        return "Ouch!";
    }

    public override void Apply(Player player)
    {
        player.TakeDamage(info.Amount);
        base.Apply(player); // then do what the parent does: jump away
    }
}
