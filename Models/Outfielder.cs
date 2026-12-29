namespace FootballPlayerStatsSystem;

internal sealed class Outfielder : Player
{
    public Outfielder(int id, string name, Team team) : base(id, name, team)
    {
    }

    public override string GetRole()
    {
        return "Outfielder";
    }
}
