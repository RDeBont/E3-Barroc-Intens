using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E3_Barroc_Intens.Models.Enums;

namespace E3_Barroc_Intens.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vul een naam in."), MaxLength(100, ErrorMessage = "De naam mag maximaal 100 tekens zijn.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vul een gebruikersnaam in."), MaxLength(50, ErrorMessage = "De gebruikersnaam mag maximaal 50 tekens zijn.")]
        public string Username { get; set; } = string.Empty;

        // Verplicht bij een nieuw account
        [Required(ErrorMessage = "Vul een wachtwoord in."), MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        public Role Role { get; set; }
        public bool IsHead { get; set; }

        public bool IsActive { get; set; } = true;

        // Voor het label 'Inactief' in de accountstabel
        [NotMapped] public bool IsInactive => !IsActive;

        // Nederlandse naam van de rol voor in de UI
        [NotMapped] public string RoleName => Role switch
        {
            Role.Purchasing => "Inkoop",
            Role.Technician => "Monteur",
            _ => Role.ToString()
        };
    }
}
