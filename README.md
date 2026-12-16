# Café Sonnenschein

Responsive Webanwendung für ein fiktives Café, umgesetzt mit **ASP.NET Core MVC** und **.NET 9**.
Neben informativen Seiten bietet die Anwendung drei interaktive Funktionen: Kontaktformular, Tischreservierung und Gästebuch.

## Screenshots

**Startseite**

<img src="https://github.com/user-attachments/assets/043350f6-b6d0-4a0d-9ba2-808897c7dac5" alt="Startseite von Café Sonnenschein" width="100%">

**Tischreservierung mit Anzeige freier Tische**

<img src="https://github.com/user-attachments/assets/39bffead-eb80-4022-b29e-22e7cd0f0183" alt="Tischreservierung" width="100%">

## Funktionen

- **Kontaktformular** – Validierung auf Client- und Serverseite über DataAnnotations
- **Tischreservierung** – zeigt für einen gewählten Zeitpunkt die freien Tische an und verhindert Doppelbuchungen
- **Gästebuch** – Einträge mit Bewertung (1–5), neueste zuerst
- **Inhaltsseiten** – Startseite, Über uns, Angebote
- **Responsive Design** – Layout für Desktop, Tablet und Smartphone

## Architektur

Klassische **MVC-Struktur**:

| Bereich | Inhalt |
|---|---|
| `Controllers` | `HomeController` (Seiten, Kontakt, Reservierung), `GaestebuchController` |
| `Models` | `KontaktModel`, `TischReservierungModel`, `GaestebuchEintragModel` |
| `Views` | Razor-Views mit gemeinsamem `_Layout` |
| `wwwroot` | CSS, JavaScript und Bilder |

- POST-Formulare sind mit `[ValidateAntiForgeryToken]` gegen CSRF geschützt
- Semantisches HTML (`header`, `nav`, `main`, `section`, `aside`, `footer`)
- Layout mit **CSS Grid**, **Flexbox** und **Media Queries**

```text
CafeSonnenschein_19.11.2025/
├── Controllers/
├── Models/
├── Views/
│   ├── Home/
│   ├── Gaestebuch/
│   └── Shared/
└── wwwroot/
```

## Technologien

C# · .NET 9 · ASP.NET Core MVC · Razor · HTML5 · CSS3 (Grid, Flexbox) · JavaScript

## Starten

**Voraussetzungen:** .NET 9 SDK

```bash
git clone https://github.com/Chivas1976/CafeSonnenschein.git
cd CafeSonnenschein
dotnet run --project CafeSonnenschein_19.11.2025
```

Anschließend die in der Konsole angezeigte Adresse im Browser öffnen.
Alternativ `CafeSonnenschein_19.11.2025.sln` in Visual Studio öffnen und mit **F5** starten.

## Bekannte Einschränkungen

Das Projekt entstand als Lernprojekt. Bewusst vereinfacht sind:

- Reservierungen und Gästebucheinträge werden nur im Arbeitsspeicher gehalten und gehen beim Neustart verloren
- Das Kontaktformular versendet keine E-Mails
- Keine automatisierten Tests

## Mögliche Erweiterungen

- Datenbank mit Entity Framework Core
- E-Mail-Versand für Kontakt und Reservierungsbestätigung
- Administrationsbereich für Reservierungen
