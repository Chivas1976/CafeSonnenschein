using System.ComponentModel.DataAnnotations;

namespace CafeSonnenschein_19._11._2025.Models
{
    public class KontaktModel
    {
        [Required(ErrorMessage = "Bitte geben Sie Ihren Namen ein.")]
        [StringLength(100, ErrorMessage = "Der Name darf maximal 100 Zeichen lang sein.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte geben Sie Ihre E-Mail-Adresse ein.")]
        [EmailAddress(ErrorMessage = "Bitte geben Sie eine gültige E-Mail-Adresse ein.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte wählen Sie ein Thema aus.")]
        public string Thema { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte wählen Sie eine Art der Anfrage aus.")]
        public string Anfrageart { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bitte geben Sie eine Nachricht ein.")]
        [StringLength(1000, ErrorMessage = "Die Nachricht darf maximal 1000 Zeichen lang sein.")]
        public string Nachricht { get; set; } = string.Empty;

        [Range(1, 20, ErrorMessage = "Die Anzahl der Gäste muss zwischen 1 und 20 liegen.")]
        public int? Gaeste { get; set; }

        [Required(ErrorMessage = "Bitte akzeptieren Sie die Datenschutzerklärung.")]
        public bool DatenschutzAkzeptiert { get; set; }
    }
}