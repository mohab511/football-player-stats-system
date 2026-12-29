# Football Player Stats System

An Object-Oriented Programming (OOP) C# (.NET) console application for tracking football teams, players, match statistics, player comparisons, and leaderboards.

## Open and run

1. Clone the repository and open `FootballPlayerStatsSystem.csproj` in Visual Studio (or run `dotnet run` from the terminal) with the .NET 11 SDK.
2. Press **Ctrl+F5** to start the program without debugging.
3. Choose **1** to load two sample teams, four players, and their match records. Choose **2** to build a roster from scratch.

The project already uses an explicit `Main` and targets `net11.0`. Data lives in memory for the current run.

## Try the finished app

| Try this | Menu keys |
|---|---|
| List the demo roster | `3` |
| See a goalkeeper's totals and match history | `6`, then player ID `2` |
| Compare Omar Hassan and Karim Nabil | `7`, then IDs `1` and `3` |
| Rank by goals or assists | `8`, then `1` for goals or `2` for assists |
| Register a player from scratch | Choose the empty roster, then use **Add** to create a team and register a player |
| Log a match | `5`, then the player's ID and the match label, goals, assists, minutes, and saves |

Example output from comparing players 1 and 3 in the demo:

```text
Player comparison
Player       Omar Hassan              Karim Nabil
Team         Falcons                  Strikers
Role         Outfielder               Outfielder
Matches      2                        2
Goals        3                        1
Assists      1                        3
Minutes      165                      150
Saves        0                        0
```

## Where to read the code

- `Models/Player.cs`, `Models/Outfielder.cs`, and `Models/Goalkeeper.cs` show the player hierarchy. The parent requires `GetRole()`, and each child supplies its own override. The menu calls it on a `Player` reference.
- `Models/Team.cs` represents each team. Registration associates a player with one of the teams already created.
- `Models/MatchStats.cs` represents one match entry. `Player.GetTotals()` adds up a player's entries.
- `FootballStatsSystem.cs` owns the `ArrayList` roster, plus team registration, player search, deletion, and ranking.
- `ConsoleMenu.cs` handles prompts, validation, and results. `Program.cs` creates the menu and starts it.

The example assigns player IDs automatically. Deleting a player removes their match history from the roster. Leaderboards rank by the selected statistic and use player ID to break ties.
