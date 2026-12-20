// CHILD CLASS: a trap that hurts the player.
// It does NOT call base.Apply(), so it stays in the same place.
public class Spike : Interactable
{
    // From the abstract method in Interactable
    protected override string GetMessage()
    {
        return "Ouch!";
    }

    public override void Apply(Player player)
    {
        player.TakeDamage(info.Amount);
    }
}
