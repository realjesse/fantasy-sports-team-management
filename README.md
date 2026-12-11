# Fantasy Sports Team Management System

## Project Overview

Use this app to create and rename fantasy teams, add players, and draft or release them. You can look up a team's roster. PerformanceService only serves sample weather data. The competition and leaderboard buttons have no API endpoints yet.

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

TeamService asks PlayerService for the players on each roster. PerformanceService runs separately.

## Setup Instructions

Install Git and the .NET 8 SDK, and have a SQL Server instance ready.

```sh
git clone https://github.com/realjesse/fantasy-sports-team-management.git
cd fantasy-sports-team-management
dotnet dev-certs https --trust
```

In the TeamService and PlayerService terminals, set `ConnectionStrings__DefaultConnection` to each service's development database connection string. Both run migrations at startup. In the TeamService terminal, also set `PlayerService__BaseUrl=https://localhost:7164`.

Run each command from the repo root in a separate terminal.

| Command | Local HTTPS URL |
| --- | --- |
| `dotnet run --project PlayerService --launch-profile https` | `https://localhost:7164` |
| `dotnet run --project TeamService --launch-profile https` | `https://localhost:7162` |
| `dotnet run --project PerformanceService --launch-profile https` | `https://localhost:7154` |

The Player page uses the local API. The Team page uses Azure by default. To try the Team page locally, point `apiBaseUrl` and `PlayerServiceUrl` in `TeamService/wwwroot/index.html` to the local TeamService and PlayerService URLs.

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

**Test each service on its own** using the setup commands and development databases.

- **TeamService** — Use curl or Postman to create a team, rename it, and fetch it by ID. Expect `201` on create and `200` on rename and read. With PlayerService stopped, the team can still load with `players: null`.
- **PlayerService** — Add a player and get their ID from `GET /players`. Check that they start undrafted, then draft, release, and delete them. Check that the player is gone from the list.
- **PerformanceService** — Run `GET /WeatherForecast` at `https://localhost:7154/swagger/index.html`. Expect five forecasts.

**Test them together** by running TeamService and PlayerService with the local URLs above. Create a team and a player, then draft the player using the new team ID. Fetch the team and check that the player appears on its roster. Release the player and fetch the team again to check that the roster no longer includes them.
