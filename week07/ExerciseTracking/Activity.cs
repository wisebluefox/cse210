using System;
using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

        return $"{date} {GetType().Name} ({_minutes} min): " +
               $"Distance: {GetDistance().ToString("0.0", CultureInfo.InvariantCulture)} miles, " +
               $"Speed: {GetSpeed().ToString("0.0", CultureInfo.InvariantCulture)} mph, " +
               $"Pace: {GetPace().ToString("0.0", CultureInfo.InvariantCulture)} min per mile";
    }

    public int GetMinutes()
    {
        return _minutes;
    }
}
