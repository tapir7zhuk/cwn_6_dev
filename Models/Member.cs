using AthleticsHub.Models.AthleticsHub.Models;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleticsHub.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        [RegularExpression(@"^\+380\d{9}$",
            ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX")]
        public string? Phone { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        public int SportsSectionId { get; set; }
        public SportsSection SportsSection { get; set; } = null!;

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

        public int Age => DateTime.Today.Year - BirthDate.Year -
                         (DateTime.Today.DayOfYear < BirthDate.DayOfYear ? 1 : 0);
    }
}