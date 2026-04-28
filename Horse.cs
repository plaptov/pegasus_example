namespace PegasusExample;

public class Horse
{
    public int Stamina { get; private set; } = 100;

    public void Run()
    {
        if (Stamina <= 0)
            return;

        Stamina -= 10;
    }
}