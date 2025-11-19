# Cafe Sonnenschein – Responsive Webanwendung mit ASP.NET Core MVC

## 1. Projektbeschreibung  
Die Webanwendung **„Cafe Sonnenschein“** wurde als moderne, responsive und barrierearme Webseite für ein fiktives Café entwickelt.  
Ziel des Projekts war es, statische und dynamische Inhalte in einer klar strukturierten **ASP.NET Core MVC Architektur** umzusetzen und dabei aktuelle Webstandards, semantisches HTML sowie moderne Layout-Techniken anzuwenden.

Die Seite vermittelt nicht nur Informationen über das Café, sondern bietet zusätzlich zwei interaktive Funktionen:  
- ein **Kontaktformular mit Validierung**, und  
- ein **Reservierungssystem**, das freie Tische für einen bestimmten Zeitpunkt berechnet.  

Darüber hinaus ermöglicht ein **Gästebuch**, dass Besucher Feedback und Bewertungen hinterlassen, welche dynamisch angezeigt werden.

---

## 2. Aufgabenstellung (Originaltext)  

> Gestalten Sie eine statische Seite (Vanilla HTML/CSS) mit statischem Inhalt oder eine dynamische Seite (ASP.NET) mit statischem oder dynamischem (Ansichtsmodell) Content.  
> Benutzen Sie möglichst semantisches HTML (`nav`, `header`, `main`, `aside` usw.).  
> Nutzen Sie moderne Layout-Möglichkeiten.  
> Die Seite soll responsive sein und sich auf verschiedenen Bildschirmgrößen anpassen.

---

## 3. Umsetzung der Anforderungen  

### Semantisches HTML  
Folgende semantische Elemente wurden implementiert:  

- `<header>` für Logo und Seitentitel  
- `<nav>` als Hauptnavigation  
- `<main>` als zentraler Inhaltsbereich  
- `<section>` für thematisch getrennte Inhaltsblöcke  
- `<aside>` für die ergänzende Bildgalerie auf der Startseite  
- `<footer>` mit rechtlichen Informationen und Copyright-Hinweisen  

Damit entspricht die Struktur den Anforderungen an semantisches, gut lesbares HTML.

### Responsives Layout  
Die Seite ist vollständig responsiv durch den Einsatz von:

- **CSS Grid** zur Grundstruktur des Seitenlayouts  
  - Aufteilung in Kopfbereich, Navigation, Inhaltsbereich und Fußzeile  
- **Flexbox** für Navigation, Formular-Elemente, Bildgalerie und Listen  
- **Media Queries** für unterschiedliche Bildschirmgrößen (Desktop, Tablet, Smartphone)  
- skalierbare Bilder und flexible Container, damit Inhalte auf kleineren Displays gut lesbar bleiben  

### Dynamischer Inhalt (Ansichtsmodell)  

Der dynamische Anteil wurde mit **ASP.NET Core MVC** und Ansichtsmodellen umgesetzt:

- **Kontaktformular**
  - Modell: `KontaktModel` mit DataAnnotations (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]` usw.)  
  - Validierung auf Client- und Serverseite  
  - Auslesen und erneutes Anzeigen des Formulars bei fehlerhaften Eingaben  
  - Erfolgsnachricht bei gültiger Eingabe  

- **Tischreservierung**
  - Modell: `TischReservierungModel`  
  - Eingabe von Name, E-Mail, Datum/Uhrzeit, Personenanzahl und Tischnummer  
  - In-Memory-Liste speichert Reservierungen während der Laufzeit  
  - Hilfsmethode ermittelt für einen Zeitpunkt alle noch freien Tische  
  - Es wird verhindert, dass derselbe Tisch zur gleichen Zeit mehrfach reserviert wird  

- **Gästebuch**
  - Modell: `GaestebuchEintragModel` mit Name, Nachricht, Bewertung (1–5) und Erstellungsdatum  
  - `GaestebuchController` verwaltet eine In-Memory-Liste aller Einträge  
  - Neue Einträge werden über ein Formular hinzugefügt  
  - Die neuesten Einträge werden absteigend nach Datum angezeigt  

Damit wird sowohl statischer als auch dynamischer Content gemäß Aufgabenstellung demonstriert.

---

## 4. Projektstruktur  

```text
/Controllers
    HomeController.cs
    GaestebuchController.cs

/Models
    KontaktModel.cs
    TischReservierungModel.cs
    GaestebuchEintragModel.cs

/Views
    /Home
        Index.cshtml
        Ueber.cshtml
        Angebote.cshtml
        Kontakt.cshtml
        Reservierung.cshtml
    /Gaestebuch
        Index.cshtml
    /Shared
        _Layout.cshtml
        _ValidationScriptsPartial.cshtml

/wwwroot
    /css
        site.css
    /images
        logo-cafe.png
        cafe-innen-1.jpg
        cafe-kaffee-1.jpg
        cafe-kuchen-1.jpg