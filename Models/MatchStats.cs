namespace FootballPlayerStatsSystem;

internal sealed class MatchStats
{
    private string matchLabel;
    private int goals;
    private int assists;
    private int minutes;
    private int saves;

    public MatchStats(string matchLabel, int goals, int assists, int minutes, int saves)
    {
        this.matchLabel = matchLabel;
        this.goals = goals;
        this.assists = assists;
        this.minutes = minutes;
        this.saves = saves;
    }

    public string MatchLabel
    {
        get { return matchLabel; }
        set { matchLabel = value; }
    }

    public int Goals
    {
        get { return goals; }
        set { goals = value; }
    }

    public int Assists
    {
        get { return assists; }
        set { assists = value; }
    }

    public int Minutes
    {
        get { return minutes; }
        set { minutes = value; }
    }

    public int Saves
    {
        get { return saves; }
        set { saves = value; }
    }
}
