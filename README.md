# Beyond Board

Intern webbapplikation för Ebeyond där uppgifter, idéer och strategidokument finns på ett ställe, så att varje uppgift kan spåras till strategin eller idén den kommer från.

Examensarbete, Webbutvecklare YH, 2026–2027 – Emma Golander och Amanda Ytterell Tedenby.

## Delar

- **Uppgiftstavla** – kort med kategori, ansvarig, deadline, estimat och historik, dra-och-släpp mellan statusar.
- **Idébank** – idéer som kan göras om till uppgifter eller utredas.
- **Dokumentpanel** – strategidokument per kategori med tabeller, bilder och versionshistorik. Uppgifter kan skapas direkt från ett dokument.

## Teknik

- **Backend:** C#, ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server
- **Frontend:** React, TypeScript, Vite, TipTap, dnd-kit
- **Drift:** Azure App Service, Azure SQL, Azure Blob Storage, GitHub Actions
- **Tillgänglighet:** WCAG 2.1 nivå AA

## Struktur

- `/api` – backend
- `/web` – frontend

## Arbetsflöde

- `main` är skyddad. Alla ändringar går via pull request som den andra granskar.
- Grennamn och commit-meddelanden börjar med Jira-nyckeln, till exempel `BB-18-backend`.

## Kom igång lokalt

Kräver .NET 10 SDK, Docker Desktop (med Rosetta på Mac med Apple-chip) och Node 22 eller senare.

1. Skapa `.env` med ett lösenord till databasen:
   `echo "MSSQL_SA_PASSWORD=Bb$(openssl rand -hex 12)" > .env`
2. Starta SQL Server: `docker compose up -d` (port 1434)
3. Installera verktyg: `dotnet tool restore`
4. Spara hemligheterna i user-secrets (se nedan)
5. Skapa databasen: `dotnet ef database update --project api/BeyondBoard.Api`
6. Starta API:et: `dotnet run --project api/BeyondBoard.Api --launch-profile https`

## Konfiguration

Inställningar som inte är hemliga ligger i `api/BeyondBoard.Api/appsettings.json`:

| Inställning | Betyder |
|---|---|
| `Jwt:Issuer`, `Jwt:Audience` | Vem som utfärdar inloggningsbeviset och vem det gäller för |
| `Jwt:ExpiresHours` | Hur länge en inloggning gäller (8 timmar) |
| `Frontend:Origin` | Adressen till frontenden, den enda som får anropa API:et (CORS) |

Hemligheter ligger **aldrig** i repot. Lokalt sparasHemligheter ligger r-secrets set "<nyckel>" "<värde>" --project api/BeyondBoard.Api`:

| Nyckel | Innehåll |
|---|---|
| `ConnectionStrings:DefaultConnection` | `Server=localhost,1434;Database=BeyondBoard;User Id=sa;Password=<från .env>;TrustServerCertificate=True` |
| `Jwt:Key` | Slumpad signeringsnyckel: `$(openssl rand -base64 64 \| tr -d '\n')` |
| `Seed:Users:0:Name`, `:Email`, `:Password`, `:AvatarColor` | Användare som skapas automatiskt vid start (lokalt). Index 1 för nästa användare. |

Inloggningen sker med en JWT-token i en httpOnly-cookie (`bb_auth`) som gäller i 8 timmar.
