// INTERFACE: a promise. Every class that uses IDamaging
// must have a GetDamage() method. Used by Enemy and Spike.
public interface IDamaging
{
    int GetDamage();
}
