// DATA CLASS: a normal C# class, NOT a MonoBehaviour.
public class Collectible
{
    // Private fields
    private string name;
    private int points;

    // Constructor with parameters
    public Collectible(string name, int points)
    {
        this.name = name;
        this.points = points;
    }

    // Properties (read only from outside)
    public string Name
    {
        get { return name; }
    }

    public int Points
    {
        get { return points; }
    }
}
