namespace PegasusExample;

public class Bird
{
    public int Stamina { get; private set; } = 100;
    public int Altitude { get; private set; } = 0;

    public void Fly()
    {
        if (Stamina <= 0)
            return;

        Stamina -= 5;
        Altitude += 10;
    }
}