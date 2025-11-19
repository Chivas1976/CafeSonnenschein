using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CafeSonnenschein_19._11._2025.Models
{
    public class TischReservierungModel
    {
        [Required(ErrorMessage = "Bitte geben Sie Ihren Namen ein.")]
        [StringLength(100, ErrorMessage = "Der Name darf maximal 100 Zeichen lang sein.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
        [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte wählen Sie Datum und Uhrzeit.")]
        [Display(Name = "Datum und Uhrzeit")]
        public DateTime DatumUhrzeit { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Bitte geben Sie die Anzahl der Personen an.")]
        [Range(1, 8, ErrorMessage = "Die Anzahl der Personen muss zwischen 1 und 8 liegen.")]
        [Display(Name = "Personen")]
        public int Personen { get; set; } = 2;

        [Required(ErrorMessage = "Bitte wählen Sie einen Tisch.")]
        [Display(Name = "Tischnummer")]
        public int TischNummer { get; set; }
    }
}