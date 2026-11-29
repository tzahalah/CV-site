# CV Site API – GitHub Portfolio

An **ASP.NET Core 8** Web API that connects to the **GitHub API** (via **Octokit**). It returns a developer's repositories as a portfolio, and it can search public repositories on GitHub.

Built independently as part of a development training program, following a written specification.

## Features

- **Portfolio:** returns all repositories of the authenticated GitHub user. For each one it returns:
  - name and link
  - main language
  - number of stars
  - number of pull requests
  - message of the latest commit
- **Search:** searches public GitHub repositories by name, language and/or user name, and returns the same details for each result.

## Tech stack

.NET 8 · ASP.NET Core Web API (controllers) · Octokit · Swagger (Swashbuckle) · Options pattern · Dependency Injection

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/users` | Portfolio of the authenticated user |
| GET | `/api/users/search?repoName=&programLang=&userName=` | Search repositories. `repoName` or `userName` is required. |

## Project structure

The solution has two projects:

```
GithubIntegration/          Class library: all GitHub access
  GithubService.cs          IGitHubService + GitHubService (Octokit client)
  Models/RepoInfo.cs        Data returned to the client
  Models/GithubIntegration.cs  Settings (Token, UserName)
CV site API/                Web API
  Controllers/UsersController.cs
  Extension.cs              AddGithubIntegration(): registers the service and its settings
  CachedServices/CachedService.cs  Caching decorator for IGitHubService (IMemoryCache)
```

`CachedService` wraps `IGitHubService` and caches the portfolio in memory. The class is written, but it is not yet registered in `Program.cs`, so the API currently calls GitHub directly.

## Running locally

1. Create a GitHub personal access token.
2. Save it with user secrets, so it never goes into the code:
   ```bash
   cd "CV site API"
   dotnet user-secrets set "GithubIntegration:Token" "<your-token>"
   ```
3. Run:
   ```bash
   dotnet run
   ```
   Swagger opens at `http://localhost:5005/swagger`.
