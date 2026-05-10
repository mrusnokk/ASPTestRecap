using System.ComponentModel.DataAnnotations;

namespace ASPTestRecap.Models
{
    public class Zaznam
    {
        public string Psc { get; set; }
        public string Okres { get; set; }
        [Required(ErrorMessage ="Povinne")]
        [RegularExpression(@"^\+420\d{9}$",ErrorMessage="cislo ve tvaru +420123456789")]
        public string Phone { get; set; }
        public string Name { get; set; }
    }
}
