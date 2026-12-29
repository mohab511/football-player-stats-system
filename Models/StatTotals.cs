namespace FootballPlayerStatsSystem;

internal readonly struct StatTotals
{
    public StatTotals(long goals, long assists, long minutes, long saves)
    {
        Goals = goals;
        Assists = assists;
        Minutes = minutes;
        Saves = saves;
    }

    public long Goals { get; }
    public long Assists { get; }
    public long Minutes { get; }
    public long Saves { get; }
}
