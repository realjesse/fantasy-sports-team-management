# Fantasy Sports Team Management System

The solution contains three ASP.NET Core Web API projects targeting .NET 8. Each service will own a different part of the fantasy sports workflow and use REST to communicate with the other services as needed.

| Service | Planned responsibilities |
| --- | --- |
| `TeamService` | Creates, updates, and lists fantasy teams. Requests player details from `PlayerService` to build team rosters. |
| `PlayerService` | Maintains the player pool and draft status. Handles drafting and releasing players and notifies `TeamService` when a roster changes. |
| `PerformanceService` | Simulates competitions and saves updated player performance statistics. |

The optional Leaderboard Service is out of scope.

## Frontend

The application entry point is [`TeamService/wwwroot/index.html`](TeamService/wwwroot/index.html). It is still the professor's starter page, so it uses a placeholder `apiBaseUrl` for all requests and includes a leaderboard request. Before end-to-end testing, enable static file serving in `TeamService`, update the page to use the appropriate service URLs, and remove the leaderboard controls and request. When the browser calls `PlayerService` or `PerformanceService` directly, those APIs need to allow the `TeamService` origin through CORS.

## Local testing

We will test on our own devices before connecting to Azure. With the .NET 8 SDK installed, run each command from the repository root in a separate terminal.

| Service | Command | Local Swagger |
| --- | --- | --- |
| `TeamService` | `dotnet run --project TeamService --launch-profile https` | http://localhost:5077/swagger |
| `PlayerService` | `dotnet run --project PlayerService --launch-profile https` | http://localhost:5098/swagger |
| `PerformanceService` | `dotnet run --project PerformanceService --launch-profile https` | http://localhost:5208/swagger |

The current scaffold exposes sample WeatherForecast endpoints in Swagger. End-to-end testing will require the fantasy sports endpoints, frontend wiring, and local database configuration.

## Azure deployment

After local testing, deploy the three APIs as separate Azure App Service apps, with `TeamService` also serving the frontend. All three APIs will use one shared Azure SQL Database for persistent storage. Configure database connections and service-to-service URLs in the App Service settings, and point the frontend at the deployed API URLs.
