using System;

public class GameTimer
{
    private int seconds;

    public event Action? TimeUp;

    private bool hasNotified = false;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }

        seconds--;

        if (seconds == 0 && !hasNotified)
        {
            hasNotified = true;
            TimeUp?.Invoke();
        }
    }
}

public class Program
{
    public static void Main()
    {
        GameTimer timer = new GameTimer(3);

        timer.TimeUp += () =>
        {
            Console.WriteLine("Polina Time!");
        };

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}
