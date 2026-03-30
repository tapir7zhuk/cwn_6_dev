using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AthleticsHub.Data;
using AthleticsHub.Models;
using Microsoft.EntityFrameworkCore;
namespace AthleticsHub.Views
{
    public partial class ReportsPage : Page
    {
        private readonly AppDbContext _db;

        public ReportsPage(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            LoadTopSections();
            LoadAvgAge();
            LoadNewMembers();
            LoadStats();
            LoadReport();
        }

        // ── Таб 1: Топ секцій ────────────────────────────────────────────

        private void LoadTopSections()
        {
            var data = _db.SportsSections
                .Include(s => s.Members)
                .Include(s => s.Trainers)
                .AsEnumerable()
                .Select(s => new
                {
                    s.Name,
                    MembersCount = s.Members.Count,
                    TrainersCount = s.Trainers.Count
                })
                .OrderByDescending(s => s.MembersCount)
                .ToList();

            TopSectionsGrid.ItemsSource = data;
        }

        // ── Таб 2: Середній вік ──────────────────────────────────────────

        private void LoadAvgAge()
        {
            var data = _db.SportsSections
                .Include(s => s.Members)
                .AsEnumerable()
                .Select(s => new
                {
                    s.Name,
                    MembersCount = s.Members.Count,
                    AvgAge = s.Members.Any()
                                    ? Math.Round(s.Members.Average(m => m.Age), 1).ToString("0.0")
                                    : "-"
                })
                .OrderBy(s => s.AvgAge)
                .ToList();

            AvgAgeGrid.ItemsSource = data;
        }

        // ── Таб 3: 5 нових учасників ────────────────────────────────────

        private void LoadNewMembers()
        {
            var data = _db.Members
                .Include(m => m.SportsSection)
                .Include(m => m.Trainer)
                .OrderByDescending(m => m.JoinedAt)
                .Take(5)
                .ToList();

            NewMembersGrid.ItemsSource = data;
        }

        // ── Таб 4: Статистика ────────────────────────────────────────────

        private void LoadStats()
        {
            StatMembers.Text = _db.Members.Count().ToString();
            StatSections.Text = _db.SportsSections.Count().ToString();
            StatTrainers.Text = _db.Trainers.Count().ToString();

            var avgAge = _db.Members.AsEnumerable().Any()
                ? Math.Round(_db.Members.AsEnumerable().Average(m => m.Age), 1)
                : 0;

            StatAvgAge.Text = avgAge.ToString("0.0");
        }

        // ── Таб 5: Звіт ──────────────────────────────────────────────────

        private void LoadReport()
        {
            var sections = _db.SportsSections
                .Include(s => s.Trainers)
                    .ThenInclude(t => t.Members)
                .OrderBy(s => s.Name)
                .ToList();

            var report = sections.Select(s => new SectionReportItem
            {
                SectionName = s.Name,
                Trainers = s.Trainers.Select(t => new TrainerReportItem
                {
                    TrainerName = t.FullName,
                    Members = t.Members
                        .Where(m => m.SportsSectionId == s.Id)
                        .OrderBy(m => m.FullName)
                        .ToList()
                }).ToList()
            }).ToList();

            ReportList.ItemsSource = report;
        }
    }

    // ── DTO для звіту ────────────────────────────────────────────────────

    public class SectionReportItem
    {
        public string SectionName { get; set; } = string.Empty;
        public List<TrainerReportItem> Trainers { get; set; } = new();
    }

    public class TrainerReportItem
    {
        public string TrainerName { get; set; } = string.Empty;
        public List<Member> Members { get; set; } = new();
    }
}