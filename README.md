# Fantasy Sports Team Management System

The solution contains three ASP.NET Core Web APIs targeting .NET 8. TeamService hosts the browser UI at [`TeamService/wwwroot/index.html`](TeamService/wwwroot/index.html).

## Architecture

```mermaid
flowchart LR
    Browser["Browser · index.html"]
    Team["TeamService"]
    Players["PlayerService"]
    Performance["PerformanceService"]
    SQL[("Shared SQL database")]

    Browser -->|"Loads UI and calls /api/team"| Team
    Browser -->|"Calls /players"| Players
    Browser -->|"Calls /api/performance"| Performance
    Team -->|"GET /players for team rosters"| Players
    Team -->|"Teams"| SQL
    Players -->|"Players and draft status"| SQL
    Performance -->|"Cumulative player stats"| SQL
```

PlayerService updates a player's `teamId` when the player is drafted or released. TeamService fetches the player pool and filters it by `teamId` when returning rosters. PerformanceService creates a stats row on a player's first simulation and uses the supplied player ID to update totals on subsequent simulations. The optional Leaderboard Service is out of scope.

## API reference

Send JSON request bodies with `Content-Type: application/json`. A dash in the request column means the endpoint takes no body.

### TeamService

| Method and path | Request body | Success response |
| --- | --- | --- |
| `GET /api/team` | — | `200` with an array of team objects |
| `GET /api/team/{id}` | — | `200` with one team object |
| `POST /api/team` | `{"teamName":"Sharks"}` | `201` with the created team and a `Location` header |
| `PUT /api/team/{id}` | `{"teamName":"Bay Sharks"}` | `200` with the updated team |

A team response includes `teamId`, `teamName`, and `players`. Roster reads include an array of player objects when PlayerService responds. The `players` field can be `null`, including on create and update.

```json
{"teamId":1,"teamName":"Sharks","players":[]}
```

An unknown team ID returns `404` on lookup or update. A blank team name returns `400`.

### PlayerService

| Method and path | Request body | Success response |
| --- | --- | --- |
| `GET /players` | — | `200` with an array of player objects |
| `POST /players` | `{"name":"Jordan Lee","position":"QB","teamName":"Tigers"}` | `200` with `Player added successfully!` |
| `PUT /players/{id}/draft?teamId={teamId}` | — | `200` with `Player drafted successfully!` |
| `PUT /players/{id}/release` | — | `200` with `Player released successfully!` |
| `DELETE /players/{id}` | — | `200` with `Player removed successfully!` |

A player in the list has this shape. The `teamName` field is supplied when adding the player, and `teamId` tracks the fantasy team assignment.

```json
{"id":4,"name":"Jordan Lee","position":"QB","teamName":"Tigers","isDrafted":false,"teamId":null}
```

Draft, release, and delete return `404` for an unknown player. Drafting an already drafted player or releasing an undrafted player returns `400`.

### PerformanceService

| Method and path | Request body | Success response |
| --- | --- | --- |
| `GET /api/performance` | — | `200` with an array of performance objects |
| `GET /api/performance/{playerId}` | — | `200` with one player's totals |
| `POST /api/performance/{playerId}/simulate` | — | `200` with the player's updated cumulative totals |

```json
{"playerId":4,"gamesPlayed":1,"yards":87,"touchdowns":2}
```

A player lookup returns `404` until their first simulation. Simulation requires a positive integer ID and currently accepts it without a PlayerService lookup.

## Local testing

1. **Set up your own SQL Server instance** (SQL Server Express works) and a development database. Install the .NET 8 SDK and trust the local HTTPS certificate with `dotnet dev-certs https --trust`.
2. **Configure the database connection** for all three services. From a PowerShell terminal at the repo root, use a connection string for your own instance and database. Set the same environment variable in each terminal or IDE run configuration that launches a service.

   ```powershell
   $env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=FantasySportsDev;Integrated Security=True;TrustServerCertificate=True'
   ```

3. **Apply the PerformanceService migration** from a terminal with that connection string set. If needed, install the matching CLI tool with `dotnet tool install --global dotnet-ef --version 8.0.33`. TeamService and PlayerService apply their own migrations on startup.

   ```powershell
   dotnet ef database update --project PerformanceService --startup-project PerformanceService
   ```

4. **Start the services** from the repository root in separate terminals. Let PlayerService finish starting before starting TeamService. Set `PlayerService__BaseUrl` to `https://localhost:7164` in the TeamService terminal or run configuration so roster reads use the local API.

   | Service | Command | Local HTTPS URL |
   | --- | --- | --- |
   | TeamService | `dotnet run --project TeamService --launch-profile https` | `https://localhost:7162` |
   | PlayerService | `dotnet run --project PlayerService --launch-profile https` | `https://localhost:7164` |
   | PerformanceService | `dotnet run --project PerformanceService --launch-profile https` | `https://localhost:7154` |

5. **Point the browser UI at the local APIs.** In TeamService's `index.html`, set `apiBaseUrl`, `PlayerServiceUrl`, and `performanceServiceUrl` to the local HTTPS URLs above. The checked-in page points to Azure. Open `https://localhost:7162`, add a player, and use **List All Players** to find their ID. Draft the player to a team and view the roster. Simulate twice for the same player and check that **Games played** increases on the second call. You can also test the performance endpoints at `https://localhost:7154/swagger`.

## Azure deployment

The Azure layout uses three Azure App Service apps and one shared Azure SQL database. Configure `DefaultConnection` on each Web App and set `PlayerService__BaseUrl` on TeamService. Apply the PerformanceService migration to Azure SQL as a separate deployment step and use the deployed API URLs in TeamService's frontend.
