using System;

namespace FitTracker.Models;

public class Training
{
    public int Id { get; set; }

    public string Exercise { get; set; } = "";

    public double Weight { get; set; }

    public int Reps { get; set; }

    public DateTime Date { get; set; }
    
}

