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
## Testa API:et från Rider

Filen `api/BeyondBoard.Api/BeyondBoard.Api.http` innehåller anrop för login, me och logout.

1. Skapa `api/BeyondBoard.Api/http-client.private.env.json` med dina lokala inloggningsuppgifter. Filen ignoreras av git och får aldrig checkas in.
   ```json
   {
     "local": {
       "email": "din@epost.se",
       "password": "ditt lokala lösenord"
     }
   }
   ```
2. Starta API:et och välj miljön **local** högst upp i `.http`-filen.
3. Kör **Logga in** först. De andra anropen använder cookien som login sparar.

## Drift i Azure

### Resurser

Allt ligger i resursgruppen `beyondboard` (Sweden Central), så att det kan flyttas som en enhet.

| Resurs | Namn | Kommentar |
|---|---|---|
| App Service | `beyondboard` | Linux, .NET 10, planen `beyondboard-plan` (Free F1). Serverar både API:et och React-appen. |
| Azure SQL | servern `beyondboard-sql`, databasen `beyondboard-db` | Gratiserbjudandet. Databasen pausar sig när den inte används och vaknar vid första anropet. |
| Hanterad identitet | `beyondboard-deploy` | Används av GitHub Actions för att deploya. |

### Appinställningar i App Service

Värdena finns bara i Azure, under **Inställningar → Miljövariabler**. De ska aldrig in i repot.

| Namn | Vad |
|---|---|
| `DefaultConnection` (anslutningssträng, typ SQLAzure) | Anslutningen till Azure SQL |
| `Jwt__Key` | Signeringsnyckel för JWT. En annan än den lokala. |
| `Frontend__Origin` | Appens egen adress, med `https://` och utan `/` på slutet |
| `Seed__Users__0__Name`, `__Email`, `__Password`, `__AvatarColor` (och `1`, `2` …) | Bara tillfälligt, när användare ska skapas. Se nedan. |

### Deploy

- När en pull request slås ihop till main bygger och deployar `.github/workflows/deploy.yml` appen automatiskt. Det går också att starta den manuellt under fliken **Actions**.
- GitHub loggar in i Azure med **OIDC**, så inga lösenord sparas i GitHub. Identiteten `beyondboard-deploy` har bara rollen **Website Contributor** på App Service:en och litar bara på main-grenen i `EbeyondAb/beyond-board`.
- GitHub-hemligheterna `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` och `AZURE_SUBSCRIPTION_ID` talar om vilken identitet som används.
- `.github/workflows/build.yml` bygger koden på varje pull request mot main. Den har inga hemligheter och ingen åtkomst till Azure.

### Databasmigreringar

Migreringar körs manuellt från en dator, efter att en PR med en ny migration har slagits ihop. Din IP-adress måste vara tillåten i SQL-serverns brandvägg. Lösenordet frågas efter utan att visas:

```bash
read -s -p "Lösenord för SQL-admin: " BB_PW && echo && dotnet ef database update --project api/BeyondBoard.Api --connection "Server=tcp:beyondboard-sql.database.windows.net,1433;Initial Catalog=beyondboard-db;User ID=<admin>;Password=$BB_PW;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;"; unset BB_PW
```

Om du får fel 40613 är databasen pausad. Vänta en minut och kör igen.

### Skapa användare i drift

1. Lägg in `Seed__Users__N__…` som appinställningar, med nya lösenord som inte används någon annanstans.
2. Spara. App Service startar då om, och seedern skapar de användare som saknas.
3. Kontrollera att inloggningen fungerar.
4. Ta bort alla `Seed__Users__…`-inställningar. Användarna finns kvar i databasen.