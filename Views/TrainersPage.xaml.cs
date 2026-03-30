using AthleticsHub.Data;
using AthleticsHub.Models;
using AthleticsHub.Models.AthleticsHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Controls;

namespace AthleticsHub.Views
{
    public partial class TrainersPage : Page
    {
        private readonly AppDbContext _db;
        private List<Trainer> _allTrainers = new();
        private Trainer? _editingTrainer = null;

        public TrainersPage(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            LoadData();
        }

        // ─── Завантаження ────────────────────────────────────────────────

        private void LoadData()
        {
            _allTrainers = _db.Trainers
                .Include(t => t.SportsSection)
                .Include(t => t.Members)
                .OrderBy(t => t.FullName)
                .ToList();

            TrainersGrid.ItemsSource = new ObservableCollection<Trainer>(_allTrainers);
            TxtCount.Text = $"Всього: {_allTrainers.Count}";
        }

        // ─── Пошук ───────────────────────────────────────────────────────

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = TxtSearch.Text.ToLower().Trim();

            var filtered = string.IsNullOrEmpty(query)
                ? _allTrainers
                : _allTrainers.Where(t =>
                    t.FullName.ToLower().Contains(query) ||
                    (t.SportsSection?.Name.ToLower().Contains(query) ?? false) ||
                    (t.Phone?.ToLower().Contains(query) ?? false))
                .ToList();

            TrainersGrid.ItemsSource = new ObservableCollection<Trainer>(filtered);
            TxtCount.Text = $"Всього: {filtered.Count}";
        }

        // ─── Вибір рядка ─────────────────────────────────────────────────

        private void TrainersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TrainersGrid.SelectedItem is not Trainer t) return;

            ShowInfoPanel();
            InfoFullName.Text = t.FullName;
            InfoSection.Text = t.SportsSection?.Name ?? "-";
            InfoPhone.Text = t.Phone ?? "-";
            InfoEmail.Text = t.Email ?? "-";
            InfoMembersCount.Text = t.Members.Count.ToString();
        }

        // ─── Кнопки ──────────────────────────────────────────────────────

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            _editingTrainer = null;
            OpenForm(null);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (TrainersGrid.SelectedItem is not Trainer selected)
            {
                MessageBox.Show("Оберіть тренера для редагування.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editingTrainer = selected;
            OpenForm(selected);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (TrainersGrid.SelectedItem is not Trainer selected)
            {
                MessageBox.Show("Оберіть тренера для видалення.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selected.Members.Count > 0)
            {
                MessageBox.Show(
                    $"Неможливо видалити тренера \"{selected.FullName}\" — він має {selected.Members.Count} учасників.\nСпочатку перепризначте або видаліть учасників.",
                    "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Видалити тренера \"{selected.FullName}\"?",
                "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _db.Trainers.Remove(selected);
                _db.SaveChanges();
                LoadData();
                ShowInfoPanel();
                ClearInfo();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FormFullName.Text))
            {
                MessageBox.Show("Введіть ПІБ.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FormSection.SelectedItem is not SportsSection section)
            {
                MessageBox.Show("Оберіть секцію.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editingTrainer is null)
            {
                var trainer = new Trainer
                {
                    FullName = FormFullName.Text.Trim(),
                    SportsSectionId = section.Id,
                    Phone = string.IsNullOrWhiteSpace(FormPhone.Text) ? null : FormPhone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(FormEmail.Text) ? null : FormEmail.Text.Trim()
                };
                _db.Trainers.Add(trainer);
            }
            else
            {
                _editingTrainer.FullName = FormFullName.Text.Trim();
                _editingTrainer.SportsSectionId = section.Id;
                _editingTrainer.Phone = string.IsNullOrWhiteSpace(FormPhone.Text) ? null : FormPhone.Text.Trim();
                _editingTrainer.Email = string.IsNullOrWhiteSpace(FormEmail.Text) ? null : FormEmail.Text.Trim();
            }

            _db.SaveChanges();
            LoadData();
            ShowInfoPanel();
            ClearInfo();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ShowInfoPanel();
            ClearInfo();
        }

        // ─── Форма ───────────────────────────────────────────────────────

        private void OpenForm(Trainer? trainer)
        {
            var sections = _db.SportsSections.OrderBy(s => s.Name).ToList();
            FormSection.ItemsSource = sections;

            if (trainer is null)
            {
                PanelTitle.Text = "Новий тренер";
                FormFullName.Text = string.Empty;
                FormSection.SelectedItem = null;
                FormPhone.Text = string.Empty;
                FormEmail.Text = string.Empty;
            }
            else
            {
                PanelTitle.Text = "Редагування";
                FormFullName.Text = trainer.FullName;
                FormSection.SelectedItem = sections.FirstOrDefault(s => s.Id == trainer.SportsSectionId);
                FormPhone.Text = trainer.Phone ?? string.Empty;
                FormEmail.Text = trainer.Email ?? string.Empty;
            }

            ShowFormPanel();
        }

        // ─── Перемикання панелей ─────────────────────────────────────────

        private void ShowInfoPanel()
        {
            PanelTitle.Text = "Інформація";
            InfoPanel.Visibility = Visibility.Visible;
            FormPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowFormPanel()
        {
            InfoPanel.Visibility = Visibility.Collapsed;
            FormPanel.Visibility = Visibility.Visible;
        }

        private void ClearInfo()
        {
            InfoFullName.Text = InfoSection.Text = InfoPhone.Text =
            InfoEmail.Text = InfoMembersCount.Text = string.Empty;
        }
    }
}