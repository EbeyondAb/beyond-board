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
