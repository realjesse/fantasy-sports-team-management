# Fantasy Sports Team Management System

## Project Overview

This app lets you create and rename fantasy teams, add players to a player pool, and draft or release players. When you view a team, the app pulls its roster from the player pool. PerformanceService currently serves sample weather data. Competition simulation and the leaderboard are unfinished.

## Technologies Used

- C# and ASP.NET Core Web API (.NET 8)
- Entity Framework Core with SQL Server or Azure SQL
- HTML, CSS, and JavaScript
- Swagger for testing PerformanceService

## Architecture Diagram

```mermaid
flowchart LR
    TeamPage["Team page"] --> Team["TeamService"]
    TeamPage --> Player["PlayerService"]
    PlayerPage["Player page"] --> Player
    Team -->|"GET /players for rosters"| Player
    Team --> Teams[("Teams table")]
    Player --> Players[("Players table")]
    Tester["Swagger or API client"] --> Performance["PerformanceService"]
```

TeamService stores fantasy teams, and PlayerService stores players and draft assignments. PerformanceService runs on its own.

## Setup Instructions

1. Install Git and the .NET 8 SDK, and get access to a SQL Server instance. Clone the repo and open it.

   ```sh
   git clone https://github.com/2shayd/fantasy-sports-team-management.git
   cd fantasy-sports-team-management
   dotnet dev-certs https --trust
   ```

2. Set `ConnectionStrings__DefaultConnection` in the TeamService and PlayerService terminals to the connection string for each service's development database. Both services apply migrations on startup. Set `PlayerService__BaseUrl` to `https://localhost:7164` in the TeamService terminal. PerformanceService needs no database.
3. Run each command in a separate terminal from the repo root. `dotnet run` restores the NuGet dependencies.

   | Command | HTTPS URL |
   | --- | --- |
   | `dotnet run --project PlayerService --launch-profile https` | `https://localhost:7164` |
   | `dotnet run --project TeamService --launch-profile https` | `https://localhost:7162` |
   | `dotnet run --project PerformanceService --launch-profile https` | `https://localhost:7154` |

The Player page at `https://localhost:7164/` uses the local API. The Team page at `https://localhost:7162/` points to Azure by default. To test that page locally, set `apiBaseUrl` and `PlayerServiceUrl` in a local copy of `TeamService/wwwroot/index.html` to the corresponding HTTPS URLs above. You can test both APIs directly with the page as it is.

## API Documentation

The APIs require no login. For requests with a JSON body, set `Content-Type: application/json`.

**TeamService**

| Method | Endpoint | Request | Response |
| --- | --- | --- | --- |
| GET | `/api/Team` | No body | `200` JSON list of teams with rosters |
| GET | `/api/Team/{id}` | Team ID in path | `200` team JSON or `404` |
| POST | `/api/Team` | JSON with `teamName` | `201` new team JSON or `400` |
| PUT | `/api/Team/{id}` | Team ID in path and JSON with `teamName` | `200` renamed team JSON, `400`, or `404` |

Example create or rename body

```json
{"teamName": "Campus Tigers"}
```

Example create response

```json
{"teamId": 3, "teamName": "Campus Tigers", "players": null}
```

**PlayerService**

| Method | Endpoint | Request | Response |
| --- | --- | --- | --- |
| GET | `/players` | No body | `200` JSON list of players |
| POST | `/players` | JSON with `name`, `position`, and `teamName` | `200` text message or `400` |
| PUT | `/players/{id}/draft?teamId={teamId}` | Player ID in path and fantasy team ID in query | `200` text message, `400` if already drafted, or `404` |
| PUT | `/players/{id}/release` | Player ID in path | `200` text message, `400` if already free, or `404` |
| DELETE | `/players/{id}` | Player ID in path | `200` text message or `404` |

Example add-player body

```json
{"name": "Jordan Lee", "position": "Quarterback", "teamName": "City Hawks"}
```

Example player returned by `GET /players` after drafting

```json
{"id": 1, "name": "Jordan Lee", "position": "Quarterback", "teamName": "City Hawks", "isDrafted": true, "teamId": 3}
```

**PerformanceService**

| Method | Endpoint | Request | Response |
| --- | --- | --- | --- |
| GET | `/WeatherForecast` | No body | `200` JSON array of five sample forecasts with `date`, `temperatureC`, `temperatureF`, and `summary` |

## Testing Guide

Start each service with the commands above and use development databases.

- **TeamService:** In Postman or curl, create a team with `POST /api/Team` and check for `201`. Use the returned ID to rename it, then fetch it and check the new name. With PlayerService stopped, a team read can still succeed with `players: null`.
- **PlayerService:** Add a player with `POST /players`, then use `GET /players` to find the ID and check that the player starts undrafted. Try drafting, releasing, and deleting the player using the routes above. Confirm the player is gone from the list after deleting.
- **PerformanceService:** Open `https://localhost:7154/swagger/index.html` and run `GET /WeatherForecast`. Expect five forecasts.
- **Together:** With TeamService pointed at the local PlayerService, create a team and a player. Draft the player using the real team ID from the create response. Fetch the team and check that its roster includes the player. Release the player, then fetch the team again and check that the player is gone from the roster.
