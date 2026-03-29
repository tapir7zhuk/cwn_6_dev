using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleticsHub.Models
{
    namespace AthleticsHub.Models
    {
        public class SportsSection
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string?  Description { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; } = DateTime.Now;

            // Навігаційні властивості
            public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
            public ICollection<Member> Members { get; set; } = new List<Member>();
        }
    }
}
