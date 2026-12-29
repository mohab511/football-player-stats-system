using System.Collections;

namespace FootballPlayerStatsSystem;

internal sealed class FootballStatsSystem
{
    // The course brief requires an ArrayList that stores objects.
    private readonly ArrayList roster;
    private readonly List<Team> teams;
    private int nextPlayerId;

    public FootballStatsSystem()
    {
        roster = new ArrayList();
        teams = new List<Team>();
        nextPlayerId = 1;
    }

    public int PlayerCount
    {
        get { return roster.Count; }
    }

    public Team? AddTeam(string name)
    {
        foreach (Team team in teams)
        {
            if (string.Equals(team.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
        }

        Team newTeam = new Team(name);
        teams.Add(newTeam);
        return newTeam;
    }

    public Team[] GetTeams()
    {
        return teams.ToArray();
    }

    public Player RegisterPlayer(string name, Team team, bool isGoalkeeper)
    {
        Player player = isGoalkeeper
            ? new Goalkeeper(nextPlayerId, name, team)
            : new Outfielder(nextPlayerId, name, team);

        roster.Add(player);
        nextPlayerId++;
        return player;
    }

    public Player? FindPlayer(int id)
    {
        foreach (Player player in roster)
        {
            if (player.Id == id)
            {
                return player;
            }
        }

        return null;
    }

    public Player[] SearchPlayers(string query)
    {
        bool isId = int.TryParse(query, out int id);
        List<Player> matches = new List<Player>();

        foreach (Player player in roster)
        {
            if ((isId && player.Id == id) ||
                player.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(player);
            }
        }

        return matches.ToArray();
    }

    public Player[] GetPlayers()
    {
        return (Player[])roster.ToArray(typeof(Player));
    }

    public void DeletePlayer(Player player)
    {
        roster.Remove(player);
    }

    public Player[] GetLeaderboard(bool sortByGoals)
    {
        return GetPlayers()
            .OrderByDescending(player =>
            {
                StatTotals totals = player.GetTotals();
                return sortByGoals ? totals.Goals : totals.Assists;
            })
            .ThenBy(player => player.Id)
            .ToArray();
    }

    public static FootballStatsSystem CreateDemo()
    {
        FootballStatsSystem system = new FootballStatsSystem();
        Team falcons = system.AddTeam("Falcons")!;
        Team strikers = system.AddTeam("Strikers")!;

        Player omar = system.RegisterPlayer("Omar Hassan", falcons, isGoalkeeper: false);
        omar.LogMatch(new MatchStats("vs Strikers", 2, 1, 90, 0));
        omar.LogMatch(new MatchStats("vs United", 1, 0, 75, 0));

        Player youssef = system.RegisterPlayer("Youssef Salem", falcons, isGoalkeeper: true);
        youssef.LogMatch(new MatchStats("vs Strikers", 0, 0, 90, 5));
        youssef.LogMatch(new MatchStats("vs United", 0, 0, 90, 3));

        Player karim = system.RegisterPlayer("Karim Nabil", strikers, isGoalkeeper: false);
        karim.LogMatch(new MatchStats("vs Falcons", 1, 2, 90, 0));
        karim.LogMatch(new MatchStats("vs United", 0, 1, 60, 0));

        Player ahmed = system.RegisterPlayer("Ahmed Farouk", strikers, isGoalkeeper: true);
        ahmed.LogMatch(new MatchStats("vs Falcons", 0, 0, 90, 4));

        return system;
    }
}
