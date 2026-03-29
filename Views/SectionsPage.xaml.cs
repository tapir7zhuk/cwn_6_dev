using AthleticsHub.Data;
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
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AthleticsHub.Views
{
    public partial class SectionsPage : Page
    {
        private readonly AppDbContext _db;
        private List<SportsSection> _allSections = new();
        private SportsSection? _editingSection = null;

        public SectionsPage(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            LoadData();
        }

        // ─── Завантаження ────────────────────────────────────────────────

        private void LoadData()
        {
            _allSections = _db.SportsSections
                .Include(s => s.Trainers)
                .Include(s => s.Members)
                .OrderBy(s => s.Name)
                .ToList();

            SectionsGrid.ItemsSource = new ObservableCollection<SportsSection>(_allSections);
            TxtCount.Text = $"Всього: {_allSections.Count}";
        }

        // ─── Пошук ───────────────────────────────────────────────────────

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = TxtSearch.Text.ToLower().Trim();

            var filtered = string.IsNullOrEmpty(query)
                ? _allSections
                : _allSections.Where(s =>
                    s.Name.ToLower().Contains(query) ||
                    (s.Description?.ToLower().Contains(query) ?? false))
                .ToList();

            SectionsGrid.ItemsSource = new ObservableCollection<SportsSection>(filtered);
            TxtCount.Text = $"Всього: {filtered.Count}";
        }

        // ─── Вибір рядка ─────────────────────────────────────────────────

        private void SectionsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SectionsGrid.SelectedItem is not SportsSection s) return;

            ShowInfoPanel();
            InfoName.Text = s.Name;
            InfoDescription.Text = s.Description ?? "-";
            InfoTrainersCount.Text = s.Trainers.Count.ToString();
            InfoMembersCount.Text = s.Members.Count.ToString();
            InfoCreatedAt.Text = s.CreatedAt.ToString("dd.MM.yyyy");
        }

        // ─── Кнопки ──────────────────────────────────────────────────────

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            _editingSection = null;
            OpenForm(null);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (SectionsGrid.SelectedItem is not SportsSection selected)
            {
                MessageBox.Show("Оберіть секцію для редагування.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editingSection = selected;
            OpenForm(selected);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SectionsGrid.SelectedItem is not SportsSection selected)
            {
                MessageBox.Show("Оберіть секцію для видалення.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Видалити секцію \"{selected.Name}\"?\nВсі тренери та учасники секції також будуть видалені.",
                "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _db.SportsSections.Remove(selected);
                _db.SaveChanges();
                LoadData();
                ShowInfoPanel();
                ClearInfo();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FormName.Text))
            {
                MessageBox.Show("Введіть назву секції.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editingSection is null)
            {
                var section = new SportsSection
                {
                    Name = FormName.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(FormDescription.Text)
                                    ? null : FormDescription.Text.Trim(),
                    CreatedAt = DateTime.Now
                };
                _db.SportsSections.Add(section);
            }
            else
            {
                _editingSection.Name = FormName.Text.Trim();
                _editingSection.Description = string.IsNullOrWhiteSpace(FormDescription.Text)
                                                ? null : FormDescription.Text.Trim();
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

        private void OpenForm(SportsSection? section)
        {
            if (section is null)
            {
                PanelTitle.Text = "Нова секція";
                FormName.Text = string.Empty;
                FormDescription.Text = string.Empty;
            }
            else
            {
                PanelTitle.Text = "Редагування";
                FormName.Text = section.Name;
                FormDescription.Text = section.Description ?? string.Empty;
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
            InfoName.Text = InfoDescription.Text = InfoTrainersCount.Text =
            InfoMembersCount.Text = InfoCreatedAt.Text = string.Empty;
        }
    }
}