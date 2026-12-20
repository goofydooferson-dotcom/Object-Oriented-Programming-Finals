// CHILD CLASS: a trap that hurts the player.
// It does NOT call base.Apply(), so it stays in the same place.
// It also uses the IDamaging interface.
public class Spike : Interactable, IDamaging
{
    // From the IDamaging interface
    public int GetDamage()
    {
        return info.Amount;
    }

    // From the abstract method in Interactable
    protected override string GetMessage()
    {
        return "Ouch!";
    }

    public override void Apply(Player player)
    {
        player.TakeDamage(this);
    }
}
