# Skill Gap Analyzer

An AI-powered web application that identifies the skill gap between a user's current abilities and a target job role — and recommends courses and certifications to close that gap.

Built with **ASP.NET Core** (backend) + **React / Vite** (frontend), powered by **Azure OpenAI** via **Microsoft Semantic Kernel**.

---

## Project Structure

```
skill-gap-analyzer/
├── backend/                        # ASP.NET Core Web API
│   ├── Controllers/
│   │   └── SkillGapController.cs   # POST /api/skillgap/analyze
│   ├── ChatWebAPI.csproj
│   ├── Program.cs
│   ├── appsettings.json            # Placeholder config (no secrets)
│   └── appsettings.Development.json
│
├── frontend/                       # React + Vite SPA
│   ├── src/
│   │   ├── App.jsx
│   │   ├── App.css
│   │   ├── main.jsx
│   │   └── index.css
│   └── .env.example                # Copy to .env.local for local dev
│
├── .gitignore
└── README.md
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 8.0+ |
| Node.js | 18+ |
| Azure OpenAI resource | gpt-4o deployment |

---

## Configuration & Secrets

> **Never commit real API keys.** The `appsettings.json` files contain only empty placeholders.

### Backend — three options (pick one)

#### Option 1 · dotnet user-secrets (recommended for local dev)

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "AzureOpenAI:ApiKey"   "YOUR_KEY"
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://<your-resource>.cognitiveservices.azure.com/"
dotnet user-secrets set "AzureOpenAI:Deployment" "gpt-4o"
```

#### Option 2 · Environment variables

```bash
export AzureOpenAI__ApiKey="YOUR_KEY"
export AzureOpenAI__Endpoint="https://<your-resource>.cognitiveservices.azure.com/"
export AzureOpenAI__Deployment="gpt-4o"
```

> ASP.NET Core maps double-underscore `__` to the `:` separator automatically.

#### Option 3 · appsettings.Development.json (local only — git-ignored when named `.local.json`)

Fill in the values directly in `appsettings.Development.json`. **Do not commit this file with real keys.**

---

### Frontend — Vite environment variable

```bash
cd frontend
cp .env.example .env.local
# Then edit .env.local:
VITE_API_BASE_URL=https://localhost:7042
```

`.env.local` is git-ignored automatically by the `.gitignore`.

---

### GitHub Actions / CI secrets

Add the following secrets under **Settings → Secrets and variables → Actions**:

| Secret name | Description |
|---|---|
| `AZURE_OPENAI_API_KEY` | Your Azure OpenAI key |
| `AZURE_OPENAI_ENDPOINT` | Your Azure OpenAI endpoint URL |
| `AZURE_OPENAI_DEPLOYMENT` | Deployment name (e.g. `gpt-4o`) |
| `VITE_API_BASE_URL` | Deployed backend URL |

Reference them in your workflow:

```yaml
env:
  AzureOpenAI__ApiKey:    ${{ secrets.AZURE_OPENAI_API_KEY }}
  AzureOpenAI__Endpoint:  ${{ secrets.AZURE_OPENAI_ENDPOINT }}
  AzureOpenAI__Deployment: ${{ secrets.AZURE_OPENAI_DEPLOYMENT }}
```

---

## Running Locally

### 1 · Backend

```bash
cd backend
dotnet restore
dotnet run
# API available at https://localhost:7042
# Scalar UI at https://localhost:7042/scalar/v1
```

### 2 · Frontend

```bash
cd frontend
npm install
npm run dev
# App available at http://localhost:5173
```

---

## API Reference

### `POST /api/skillgap/analyze`

**Request body**
```json
{
  "targetRole": "AI Agent Developer",
  "currentSkills": "C#, Python, SQL"
}
```

**Response**
```json
{
  "missingSkills": ["Prompt engineering", "Vector databases", "..."],
  "coursesToTake": ["LangChain for Beginners", "..."],
  "certificationSuggestions": ["Azure AI Engineer Associate", "..."]
}
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend framework | ASP.NET Core 8 |
| AI orchestration | Microsoft Semantic Kernel |
| LLM | Azure OpenAI (gpt-4o) |
| API docs | Scalar / OpenAPI |
| Frontend | React 18 + Vite |
| Styling | Plain CSS (CSS variables) |

---

## License

MIT
