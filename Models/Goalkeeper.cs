namespace FootballPlayerStatsSystem;

internal sealed class Goalkeeper : Player
{
    public Goalkeeper(int id, string name, Team team) : base(id, name, team)
    {
    }

    public override string GetRole()
    {
        return "Goalkeeper";
    }
}
