using System.ComponentModel.DataAnnotations;

namespace ASPTestRecap.Models
{
    public class Psc
    {
        [Required(ErrorMessage="ZadejToKurva!")]
        [RegularExpression(@"^\d{5}$",ErrorMessage = "Zadej to spravne kokot!")]
        public string psc { get; set; }
    }
}
