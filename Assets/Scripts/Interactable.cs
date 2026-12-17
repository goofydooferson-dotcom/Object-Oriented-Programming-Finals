using UnityEngine;

// BASE CLASS for everything that does something to the player when touched
// (Apple, Enemy, Spike). The touch code is written only here, once.
public class Interactable : MonoBehaviour
{
    // protected: the child classes can use these, other classes cannot
    [SerializeField] protected string itemName = "Item";
    [SerializeField] protected int amount = 10;

    protected ItemInfo info;  // object made from my data class
    protected Player target;  // the player (Enemy uses it to chase)

    void Start()
    {
        info = new ItemInfo(itemName, amount);
        target = FindFirstObjectByType<Player>();
    }

    // Shared touch code: runs for every child class
    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null && player.IsPlaying)
        {
            Debug.Log("Touched " + info.Name);
            Apply(player);
        }
    }

    // VIRTUAL: each child class overrides this to say what happens.
    // Default behaviour: jump to a new place away from the player.
    // public, because Player also calls it (in Grab) through an array.
    public virtual void Apply(Player player)
    {
        MoveAwayFrom(player.transform.position);
    }

    // Jump to a random place that is at least 6 units away from the player
    protected void MoveAwayFrom(Vector3 playerPos)
    {
        Vector3 newPos;
        do
        {
            newPos = new Vector3(Random.Range(-9f, 9f), transform.position.y, Random.Range(-9f, 9f));
        }
        while (Vector3.Distance(newPos, playerPos) < 6f);

        transform.position = newPos;
    }
}
