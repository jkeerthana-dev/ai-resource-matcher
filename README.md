# TalentFlow — AI Resource Matcher

A portfolio-ready full-stack resource management demo. Recruiters paste a job description, the API evaluates available employee profiles, ranks candidates, explains matched/missing skills, and can generate a candidate profile or client submission email.

## Technology

- **Frontend:** React 19, Vite, Axios, Lucide icons
- **Backend:** ASP.NET Core Web API (.NET 10), EF Core 10
- **Database:** SQL Server
- **AI:** OpenAI Chat Completions API (configurable model); transparent keyword-based fallback when no key is configured

## Features

- Employee directory: list, search, create and delete employee profiles
- Seeded sample employee profiles
- Job-description-based candidate matching
- Match score, matched skills, missing job-description terms and explanation
- AI-generated technical candidate profile
- AI-generated client submission email
- Swagger API documentation and health endpoint
- SQL Server persistence through EF Core

## Architecture

```text
React + Vite (localhost:5173)
        |
        | Axios / REST
        v
ASP.NET Core Web API (localhost:5080)
        |                    |
        v                    v
EF Core / SQL Server     AiService
                             |
                  OpenAI API (if configured)
                             |
                  Keyword fallback (no key)
```

## Prerequisites

- .NET 10 SDK
- Node.js 20+ and npm
- Docker Desktop (or a local SQL Server instance)
- Optional: OpenAI API key for LLM-based matching and generation

## 1. Start SQL Server

From the project root:

```bash
docker compose up -d sqlserver
```

The local SQL Server uses `sa` / `Your_password123` and publishes port `1433`. Change the password in `docker-compose.yml` and `backend/appsettings.json` if needed. Do not use this demo password outside local development.

## 2. Configure and start the API

```bash
cd backend
dotnet restore
dotnet run --urls http://localhost:5080
```

On first startup, the API creates the demo database and inserts sample employees. Swagger: <http://localhost:5080/swagger>. Health: <http://localhost:5080/health>.

### Enable OpenAI

Set an environment variable before starting the API. Keep secrets out of source control.

PowerShell:

```powershell
$env:OpenAI__ApiKey="YOUR_API_KEY"
$env:OpenAI__Model="gpt-4.1-mini"
dotnet run --urls http://localhost:5080
```

macOS/Linux:

```bash
export OpenAI__ApiKey="YOUR_API_KEY"
export OpenAI__Model="gpt-4.1-mini"
dotnet run --urls http://localhost:5080
```

If no API key is supplied, candidate matching runs in keyword-fallback mode. Profile/email generation returns a clearly labelled demo response containing the source employee data. That fallback is useful for testing the end-to-end application but is **not generative AI**.

## 3. Start the React app

Open another terminal:

```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```

Open <http://localhost:5173>.

## 4. Try the full flow

1. Open **AI Talent Match**. The sample job description is prefilled.
2. Click **Find best candidates**.
3. Review each candidate's score, matched skills, missing terms and explanation.
4. Click **Generate profile** to create a technical profile.
5. Click **Draft submission** to generate a client email.
6. Open **People directory** to search, add or delete employee records.

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/health` | API health |
| GET | `/api/employees` | List employees |
| GET | `/api/employees/{id}` | Get one employee |
| POST | `/api/employees` | Create employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |
| POST | `/api/talentmatch/find-best-candidates` | Rank available candidates against a job description |
| POST | `/api/talentmatch/search` | Alias for candidate search |
| GET | `/api/talentmatch/generate-profile/{employeeId}` | Generate candidate profile |
| GET | `/api/talentmatch/generate-submission/{employeeId}` | Generate client submission email |

Example request:

```json
{
  "jobDescription": "Need a .NET developer with 4+ years, ASP.NET Core Web API, SQL Server, Azure and microservices experience.",
  "top": 5
}
```

## Push to your personal GitHub

Create an empty GitHub repository, then run these commands from this folder:

```bash
git init
git add .
git commit -m "Build AI resource matcher full-stack application"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/ai-resource-matcher.git
git push -u origin main
```

Before pushing, confirm `.env`, API keys, passwords and real employee data are not committed. The included `.gitignore` excludes common local secrets and build folders.

## Important engineering notes

- The AI ranking is an assistant, not an employment decision system. A human recruiter must validate every recommendation.
- The no-key fallback uses simple keyword overlap and a lightweight experience contribution. Its score is illustrative, not a statistically calibrated probability.
- This is a portfolio/demo starter, not a production HR platform. Before production use, add authentication/authorization, audit logging, PII controls, rate limiting, robust migrations, observability, tests, and a documented fairness review. Do not use protected characteristics in matching.
- `EnsureCreated` is used to keep the demo easy to start. Replace it with EF Core migrations for an evolving production schema.
