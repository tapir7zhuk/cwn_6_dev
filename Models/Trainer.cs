using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AthleticsHub.Models
{
    using System.ComponentModel.DataAnnotations;

    namespace AthleticsHub.Models
    {
        public class Trainer
        {
            public int Id { get; set; }

            [Required]
            public string FullName { get; set; } = string.Empty;

            [RegularExpression(@"^\+380\d{9}$",
                ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX")]
            public string? Phone { get; set; }

            [EmailAddress(ErrorMessage = "Невірний формат email")]
            public string? Email { get; set; }

            public int SportsSectionId { get; set; }
            public SportsSection SportsSection { get; set; } = null!;

            public ICollection<Member> Members { get; set; } = new List<Member>();
        }
    }
}
