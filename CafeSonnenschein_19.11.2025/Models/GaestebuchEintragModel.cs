using System;
using System.ComponentModel.DataAnnotations;

namespace CafeSonnenschein_19._11._2025.Models
{
    public class GaestebuchEintragModel
    {
        [Required(ErrorMessage = "Bitte geben Sie Ihren Namen ein.")]
        [StringLength(100, ErrorMessage = "Der Name darf maximal 100 Zeichen lang sein.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte geben Sie eine Nachricht ein.")]
        [StringLength(500, ErrorMessage = "Die Nachricht darf maximal 500 Zeichen lang sein.")]
        [Display(Name = "Ihre Nachricht")]
        public string Nachricht { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Die Bewertung muss zwischen 1 und 5 liegen.")]
        [Display(Name = "Bewertung (1–5)")]
        public int Bewertung { get; set; } = 5;

        public DateTime Erstellungsdatum { get; set; } = DateTime.Now;
    }
}