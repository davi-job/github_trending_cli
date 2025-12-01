# Github Trending CLI

A command-line interface tool to fetch and display trending repositories from the GitHub API.

## How It Works

This tool calls the GitHub Search API to retrieve repositories created within a specified duration (`day`, `week`, `month`, or `year`) and sorts them by stargazer count (descending). It then prints each repository's full name, primary language, star count, and description in a readable format.

### Key Features

- Fetches trending repositories using the GitHub Search API.
- Supports time-based filtering: day, week, month, year.
- Supports limiting the number of returned repositories.
- Displays repository name, description, language, and star count.
- Graceful error handling with clear messages.
- Lightweight single-file CLI.

## Tech Used

- **C#**: Primary language.
- **.NET 10.0**: Target framework.
- **GitHub REST API**: Data source.
- **System.Net.Http.Json**: JSON serialization helpers.

## Prerequisites

- .NET 10.0 SDK installed.
- Internet access (GitHub API rate limits apply for unauthenticated calls).

## Setup

1. Clone the repository:

```bash
git clone https://github.com/davi-job/github_trending_cli.git
cd github_trending_cli
```

2. Build the project:

```bash
dotnet build
```

## How to Run

Flags:

- `--limit <int>` or `-l <int>`: Number of repositories to return (default: 10)
- `--duration <day|week|month|year>` or `-d <day|week|month|year>`: Time window (default: week)

Examples:

```bash
dotnet run
```

```bash
dotnet run --limit 5
```

```bash
dotnet run --duration month
```

```bash
dotnet run --duration year --limit 3
```

```bash
dotnet run -l 15 -d day
```

## Available Durations

- `day`: Repositories created in the last 24 hours
- `week`: Repositories created in the last 7 days
- `month`: Repositories created in the last month
- `year`: Repositories created in the last year

## Output Example

```bash
-- octocat/Hello-World - Stars: 1234 -- 
C#
An example repository description.
```

## Project URL

[Backend Roadmap Projects](https://roadmap.sh/projects/github-trending-cli)
