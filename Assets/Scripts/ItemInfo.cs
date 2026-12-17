// DATA CLASS: a normal C# class, NOT a MonoBehaviour.
// Holds the name and the amount (heal or damage) of an Interactable.
public class ItemInfo
{
    // Private fields
    private string name;
    private int amount;

    // Constructor with parameters
    public ItemInfo(string name, int amount)
    {
        this.name = name;
        this.amount = amount;
    }

    // Properties (read only from outside)
    public string Name
    {
        get { return name; }
    }

    public int Amount
    {
        get { return amount; }
    }
}
