namespace FootballPlayerStatsSystem;

internal abstract class Player
{
    private int id;
    private string name;
    private Team team;
    private readonly List<MatchStats> matches;

    protected Player(int id, string name, Team team)
    {
        this.id = id;
        this.name = name;
        this.team = team;
        matches = new List<MatchStats>();
    }

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public Team Team
    {
        get { return team; }
        set { team = value; }
    }

    public int MatchCount
    {
        get { return matches.Count; }
    }

    public abstract string GetRole();

    public void LogMatch(MatchStats match)
    {
        matches.Add(match);
    }

    public MatchStats[] GetMatches()
    {
        return matches.ToArray();
    }

    public StatTotals GetTotals()
    {
        long goals = 0;
        long assists = 0;
        long minutes = 0;
        long saves = 0;

        foreach (MatchStats match in matches)
        {
            goals += match.Goals;
            assists += match.Assists;
            minutes += match.Minutes;
            saves += match.Saves;
        }

        return new StatTotals(goals, assists, minutes, saves);
    }
}
