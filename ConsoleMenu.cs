namespace FootballPlayerStatsSystem;

internal sealed class ConsoleMenu
{
    private FootballStatsSystem system;

    public ConsoleMenu()
    {
        system = new FootballStatsSystem();
    }

    public void Run()
    {
        try
        {
            Console.WriteLine("Football Player Stats System");
            Console.WriteLine("1. Explore with demo data");
            Console.WriteLine("2. Start with an empty roster");

            if (ReadNumber("Choose how to start: ", 1, 2) == 1)
            {
                system = FootballStatsSystem.CreateDemo();
                Console.WriteLine("Demo loaded: 2 teams, 4 players.");
            }

            RunMainMenu();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
            Console.WriteLine("Input closed. Goodbye.");
        }
    }

    private void RunMainMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("""
                Main menu
                1. Add
                2. Search
                3. Display all
                4. Delete
                5. Log match statistics
                6. Display full player statistics
                7. Compare two players
                8. Leaderboards
                9. Exit
                """);

            switch (ReadNumber("Choose an option: ", 1, 9))
            {
                case 1:
                    ShowAddMenu();
                    break;
                case 2:
                    Search();
                    break;
                case 3:
                    PrintPlayers(system.GetPlayers());
                    break;
                case 4:
                    Delete();
                    break;
                case 5:
                    LogMatch();
                    break;
                case 6:
                    ShowFullStatistics();
                    break;
                case 7:
                    Compare();
                    break;
                case 8:
                    ShowLeaderboard();
                    break;
                case 9:
                    Console.WriteLine("Goodbye.");
                    return;
            }
        }
    }

    private void ShowAddMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Add a player");
        Console.WriteLine("2. Add a team");
        Console.WriteLine("3. Back");

        switch (ReadNumber("Choose an option: ", 1, 3))
        {
            case 1:
                RegisterPlayer();
                break;
            case 2:
                AddTeam();
                break;
            case 3:
                return;
        }
    }

    private void AddTeam()
    {
        string name = ReadRequiredText("Team name: ");
        Team? team = system.AddTeam(name);

        Console.WriteLine(team is null
            ? "A team with that name already exists."
            : $"Added team {team.Name}.");
    }

    private void RegisterPlayer()
    {
        Team[] teams = system.GetTeams();

        if (teams.Length == 0)
        {
            Console.WriteLine("Add a team from the Add menu before registering a player.");
            return;
        }

        string name = ReadRequiredText("Player name: ");
        Console.WriteLine("1. Outfielder");
        Console.WriteLine("2. Goalkeeper");
        bool isGoalkeeper = ReadNumber("Player role: ", 1, 2) == 2;

        for (int i = 0; i < teams.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {teams[i].Name}");
        }

        int teamNumber = ReadNumber("Team number: ", 1, teams.Length);
        Player player = system.RegisterPlayer(name, teams[teamNumber - 1], isGoalkeeper);
        Console.WriteLine($"Registered #{player.Id} {player.Name} as {player.GetRole()} for {player.Team.Name}.");
    }

    private void Search()
    {
        if (system.PlayerCount == 0)
        {
            Console.WriteLine("There are no registered players.");
            return;
        }

        string query = ReadRequiredText("Player name or ID: ");
        Player[] players = system.SearchPlayers(query);

        if (players.Length == 0)
        {
            Console.WriteLine("No matching players found.");
            return;
        }

        PrintPlayers(players);
    }

    private static void PrintPlayers(Player[] players)
    {
        if (players.Length == 0)
        {
            Console.WriteLine("There are no registered players.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("{0,4}  {1,-22}  {2,-12}  {3,-18}  {4,7}",
            "ID", "Player", "Role", "Team", "Matches");

        foreach (Player player in players)
        {
            Console.WriteLine("{0,4}  {1,-22}  {2,-12}  {3,-18}  {4,7}",
                player.Id, Fit(player.Name, 22), player.GetRole(), Fit(player.Team.Name, 18), player.MatchCount);
        }
    }

    private void Delete()
    {
        Player? player = ReadPlayer("Player ID to delete: ");

        if (player is null)
        {
            return;
        }

        system.DeletePlayer(player);
        Console.WriteLine($"Deleted #{player.Id} {player.Name} and their match history.");
    }

    private void LogMatch()
    {
        Player? player = ReadPlayer("Player ID to log statistics for: ");

        if (player is null)
        {
            return;
        }

        string label = ReadRequiredText("Match label (e.g. vs Falcons): ");
        int goals = ReadNumber("Goals: ", 0);
        int assists = ReadNumber("Assists: ", 0);
        int minutes = ReadNumber("Minutes played: ", 0);
        int saves = ReadNumber("Saves: ", 0);

        player.LogMatch(new MatchStats(label, goals, assists, minutes, saves));
        Console.WriteLine($"Logged {label} for {player.Name}.");
    }

    private void ShowFullStatistics()
    {
        Player? player = ReadPlayer("Player ID: ");

        if (player is null)
        {
            return;
        }

        StatTotals totals = player.GetTotals();
        Console.WriteLine();
        Console.WriteLine($"#{player.Id} {player.Name} — {player.GetRole()} — {player.Team.Name}");
        Console.WriteLine($"Matches: {player.MatchCount} | Goals: {totals.Goals} | Assists: {totals.Assists} | Minutes: {totals.Minutes} | Saves: {totals.Saves}");
        Console.WriteLine("Match history");

        MatchStats[] matches = player.GetMatches();

        if (matches.Length == 0)
        {
            Console.WriteLine("No matches logged yet.");
            return;
        }

        foreach (MatchStats match in matches)
        {
            Console.WriteLine($"  {match.MatchLabel} | Goals: {match.Goals} | Assists: {match.Assists} | Minutes: {match.Minutes} | Saves: {match.Saves}");
        }
    }

    private void Compare()
    {
        if (system.PlayerCount < 2)
        {
            Console.WriteLine("Register at least two players to compare them.");
            return;
        }

        Player? first = ReadPlayer("First player ID: ");
        if (first is null)
        {
            return;
        }

        Player? second = ReadPlayer("Second player ID: ");
        if (second is null)
        {
            return;
        }

        if (first.Id == second.Id)
        {
            Console.WriteLine("Choose two different player IDs.");
            return;
        }

        PrintComparison(first, second);
    }

    private static void PrintComparison(Player first, Player second)
    {
        const string row = "{0,-12} {1,-24} {2,-24}";
        StatTotals left = first.GetTotals();
        StatTotals right = second.GetTotals();

        Console.WriteLine();
        Console.WriteLine("Player comparison");
        Console.WriteLine(row, "Player", Fit(first.Name, 24), Fit(second.Name, 24));
        Console.WriteLine(row, "Team", Fit(first.Team.Name, 24), Fit(second.Team.Name, 24));
        Console.WriteLine(row, "Role", first.GetRole(), second.GetRole());
        Console.WriteLine(row, "Matches", first.MatchCount, second.MatchCount);
        Console.WriteLine(row, "Goals", left.Goals, right.Goals);
        Console.WriteLine(row, "Assists", left.Assists, right.Assists);
        Console.WriteLine(row, "Minutes", left.Minutes, right.Minutes);
        Console.WriteLine(row, "Saves", left.Saves, right.Saves);
    }

    private void ShowLeaderboard()
    {
        if (system.PlayerCount == 0)
        {
            Console.WriteLine("There are no registered players.");
            return;
        }

        Console.WriteLine("1. Top scorers");
        Console.WriteLine("2. Top assists");
        bool sortByGoals = ReadNumber("Choose a leaderboard: ", 1, 2) == 1;
        Player[] leaders = system.GetLeaderboard(sortByGoals);

        Console.WriteLine();
        Console.WriteLine(sortByGoals ? "Top scorers" : "Top assists");
        Console.WriteLine("{0,4}  {1,-22}  {2,-18}  {3,8}",
            "Rank", "Player", "Team", sortByGoals ? "Goals" : "Assists");

        for (int i = 0; i < leaders.Length; i++)
        {
            Player player = leaders[i];
            StatTotals totals = player.GetTotals();
            Console.WriteLine("{0,4}  {1,-22}  {2,-18}  {3,8}",
                i + 1, Fit(player.Name, 22), Fit(player.Team.Name, 18), sortByGoals ? totals.Goals : totals.Assists);
        }
    }

    private Player? ReadPlayer(string prompt)
    {
        if (system.PlayerCount == 0)
        {
            Console.WriteLine("There are no registered players.");
            return null;
        }

        int id = ReadNumber(prompt, 1);
        Player? player = system.FindPlayer(id);

        if (player is null)
        {
            Console.WriteLine("No player has that ID.");
        }

        return player;
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            string value = ReadInput(prompt);

            if (value.Length > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadNumber(string prompt, int minimum, int maximum = int.MaxValue)
    {
        while (true)
        {
            string input = ReadInput(prompt);

            if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine(maximum == int.MaxValue
                ? $"Enter a whole number of at least {minimum}."
                : $"Enter a whole number from {minimum} to {maximum}.");
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (input is null)
        {
            throw new EndOfStreamException();
        }

        return input.Trim();
    }

    private static string Fit(string text, int width)
    {
        return text.Length <= width ? text : text[..(width - 3)] + "...";
    }
}
