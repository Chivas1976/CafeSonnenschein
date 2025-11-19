
using Microsoft.AspNetCore.Mvc;
using CafeSonnenschein_19._11._2025.Models;


namespace CafeSonnenschein_19._11._2025.Controllers
{
    public class HomeController : Controller
    {
        // einfache In-Memory-Liste für Reservierungen (nur während der Laufzeit)
        private static readonly List<TischReservierungModel> _reservierungen
            = new List<TischReservierungModel>();

        // ... postoje?e akcije Index, Ueber, Angebote, Kontakt

        public IActionResult Index()
        {
            return View();
        }

        // Über uns
        public IActionResult Ueber()
        {
            return View();
        }

        // Angebote
        public IActionResult Angebote()
        {
            return View();
        }

        // Kontakt (Formular anzeigen)
        [HttpGet]
        public IActionResult Kontakt()
        {
            return View();
        }
        // Kontakt (Formular absenden)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Kontakt(KontaktModel modell)
        {
            if (!ModelState.IsValid)
            {
                // Formular mit Fehlermeldungen erneut anzeigen
                return View(modell);
            }

            // Hier könnte man z.B. eine E-Mail senden oder Daten speichern

            ViewBag.Erfolg = "Vielen Dank für Ihre Nachricht. Wir melden uns so schnell wie möglich.";
            ModelState.Clear();

            // Leeres Formular nach erfolgreichem Absenden
            return View(new KontaktModel());
        }
        // Reservierung (Tische anzeigen und Formular)
        [HttpGet]
        public IActionResult Reservierung(DateTime? zeitpunkt)
        {
            var modell = new TischReservierungModel();

            // Standard: nächster voller Stunde
            DateTime basisZeit = zeitpunkt ?? DateTime.Now.AddHours(1);
            basisZeit = new DateTime(basisZeit.Year, basisZeit.Month, basisZeit.Day, basisZeit.Hour, 0, 0);

            modell.DatumUhrzeit = basisZeit;

            ViewBag.FreieTische = ErmittleFreieTische(basisZeit);
            return View(modell);
        }

        // Reservierung (Formular absenden)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reservierung(TischReservierungModel modell)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.FreieTische = ErmittleFreieTische(modell.DatumUhrzeit);
                return View(modell);
            }

            // prüfen, ob Tisch zu diesem Zeitpunkt schon reserviert ist
            bool bereitsBelegt = _reservierungen.Any(r =>
                r.TischNummer == modell.TischNummer &&
                r.DatumUhrzeit == modell.DatumUhrzeit);

            if (bereitsBelegt)
            {
                ModelState.AddModelError(string.Empty,
                    "Dieser Tisch ist zu diesem Zeitpunkt bereits reserviert. Bitte wählen Sie einen anderen Tisch oder eine andere Zeit.");
                ViewBag.FreieTische = ErmittleFreieTische(modell.DatumUhrzeit);
                return View(modell);
            }

            _reservierungen.Add(modell);

            ViewBag.Erfolg = "Ihre Reservierung wurde gespeichert. Vielen Dank!";
            ViewBag.FreieTische = ErmittleFreieTische(modell.DatumUhrzeit);

            // leeres Formular mit gleicher Zeit, damit man weitere Reservierungen machen kann
            var neuesModell = new TischReservierungModel
            {
                DatumUhrzeit = modell.DatumUhrzeit
            };

            return View(neuesModell);
        }

        // Hilfsmethode: freie Tische für einen Zeitpunkt
        private List<int> ErmittleFreieTische(DateTime zeitpunkt)
        {
            // wir nehmen an, das Cafe hat Tische 1 bis 6
            var alleTische = Enumerable.Range(1, 6).ToList();

            var belegteTische = _reservierungen
                .Where(r => r.DatumUhrzeit == zeitpunkt)
                .Select(r => r.TischNummer)
                .ToList();

            var freieTische = alleTische.Except(belegteTische).ToList();
            return freieTische;
        }
    }

}
