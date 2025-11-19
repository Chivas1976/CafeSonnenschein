using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CafeSonnenschein_19._11._2025.Models;

namespace CafeSonnenschein_19._11._2025.Controllers
{
    public class GaestebuchController : Controller
    {
        // einfache In-Memory-Liste (geht verloren, wenn die Anwendung neu gestartet wird)
        private static readonly List<GaestebuchEintragModel> _eintraege
            = new List<GaestebuchEintragModel>();

        // Liste anzeigen + Formular
        [HttpGet]
        public IActionResult Index()
        {
            var neueNachricht = new GaestebuchEintragModel();
            ViewBag.Eintraege = _eintraege
                .OrderByDescending(e => e.Erstellungsdatum)
                .ToList();

            return View(neueNachricht);
        }

        // Formular absenden
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(GaestebuchEintragModel modell)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Eintraege = _eintraege
                    .OrderByDescending(e => e.Erstellungsdatum)
                    .ToList();
                return View(modell);
            }

            modell.Erstellungsdatum = DateTime.Now;
            _eintraege.Add(modell);

            ViewBag.Erfolg = "Vielen Dank für Ihr Feedback!";
            ViewBag.Eintraege = _eintraege
                .OrderByDescending(e => e.Erstellungsdatum)
                .ToList();

            // leeres Formular
            return View(new GaestebuchEintragModel());
        }
    }
}