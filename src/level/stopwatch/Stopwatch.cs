using System;
using Godot;

public class Stopwatch
{
    bool isRunning;
    private ulong startedAt;
    private ulong elapsedTime;

    public void Start()
    {
        if (!isRunning)
        {
            GD.Print("Stopwatch started at: " + Time.GetTicksMsec());
            startedAt = Time.GetTicksMsec();
            isRunning = true;
        }
    }

    public double Stop()
    {
        if (isRunning)
        {
            elapsedTime += Time.GetTicksMsec() - startedAt;
            GD.Print("Stopwatch stopped at: " + Time.GetTicksMsec() + " (elapsedTime: " + elapsedTime + ")");
            isRunning = false;
            TimeSpan elapsed = TimeSpan.FromMilliseconds((double)elapsedTime);
            return elapsed.TotalSeconds;
        }
        return 0;
    }

    public void Reset()
    {
        elapsedTime = 0;
        isRunning = false;
    }

    public double TotalSeconds
    {
        get
        {
            if (isRunning)
            {
                return (elapsedTime + Time.GetTicksMsec() - startedAt) / 1000.0;
            }
            // If it is not running, just return the elapsed time so far.
            return elapsedTime / 1000.0;
        }
    }
}