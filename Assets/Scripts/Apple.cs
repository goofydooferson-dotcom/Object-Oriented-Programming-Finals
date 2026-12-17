// CHILD CLASS: increases health and the score.
public class Apple : Interactable
{
    protected override void Apply(Player player)
    {
        player.Heal(info.Amount);
        player.AddApple();
        base.Apply(player); // then do what the parent does: move to a new place
    }
}
