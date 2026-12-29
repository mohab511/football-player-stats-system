namespace FootballPlayerStatsSystem;

internal sealed class Team
{
    private string name;

    public Team(string name)
    {
        this.name = name;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
}
