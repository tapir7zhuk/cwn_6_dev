using AthleticsHub.Data;
using AthleticsHub.Models;
using AthleticsHub.Models.AthleticsHub.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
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

namespace AthleticsHub.Views
{
    public partial class MembersPage : Page
    {
        private readonly AppDbContext _db;
        private List<Member> _allMembers = new();
        private Member? _editingMember = null;

        public MembersPage(AppDbContext db)
        {
            _db = db;
            InitializeComponent();
            LoadData();
        }

        // ─── Завантаження даних ──────────────────────────────────────────

        private void LoadData()
        {
            _allMembers = _db.Members
                .Include(m => m.SportsSection)
                .Include(m => m.Trainer)
                .OrderBy(m => m.FullName)
                .ToList();

            MembersGrid.ItemsSource = new ObservableCollection<Member>(_allMembers);
            TxtCount.Text = $"Всього: {_allMembers.Count}";
        }

        // ─── Пошук ──────────────────────────────────────────────────────

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = TxtSearch.Text.ToLower().Trim();

            var filtered = string.IsNullOrEmpty(query)
                ? _allMembers
                : _allMembers.Where(m =>
                    m.FullName.ToLower().Contains(query) ||
                    (m.SportsSection?.Name.ToLower().Contains(query) ?? false) ||
                    (m.Trainer?.FullName.ToLower().Contains(query) ?? false))
                .ToList();

            MembersGrid.ItemsSource = new ObservableCollection<Member>(filtered);
            TxtCount.Text = $"Всього: {filtered.Count}";
        }

        // ─── Вибір рядка → інфо панель ──────────────────────────────────

        private void MembersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MembersGrid.SelectedItem is not Member m) return;

            ShowInfoPanel();

            InfoFullName.Text = m.FullName;
            InfoBirthDate.Text = m.BirthDate.ToString("dd.MM.yyyy");
            InfoAge.Text = m.Age.ToString();
            InfoSection.Text = m.SportsSection?.Name ?? "-";
            InfoTrainer.Text = m.Trainer?.FullName ?? "-";
            InfoPhone.Text = m.Phone ?? "-";
            InfoJoinedAt.Text = m.JoinedAt.ToString("dd.MM.yyyy");
        }

        // ─── Кнопки ─────────────────────────────────────────────────────

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            _editingMember = null;
            OpenForm(null);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (MembersGrid.SelectedItem is not Member selected)
            {
                MessageBox.Show("Оберіть учасника для редагування.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editingMember = selected;
            OpenForm(selected);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MembersGrid.SelectedItem is not Member selected)
            {
                MessageBox.Show("Оберіть учасника для видалення.",
                    "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Видалити учасника \"{selected.FullName}\"?",
                "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _db.Members.Remove(selected);
                _db.SaveChanges();
                LoadData();
                ShowInfoPanel();
                ClearInfo();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валідація
            if (string.IsNullOrWhiteSpace(FormFullName.Text))
            {
                MessageBox.Show("Введіть ПІБ.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FormBirthDate.SelectedDate is null)
            {
                MessageBox.Show("Оберіть дату народження.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FormSection.SelectedItem is not SportsSection section)
            {
                MessageBox.Show("Оберіть секцію.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (FormTrainer.SelectedItem is not Trainer trainer)
            {
                MessageBox.Show("Оберіть тренера.", "Увага",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_editingMember is null)
            {
                // Додавання
                var member = new Member
                {
                    FullName = FormFullName.Text.Trim(),
                    BirthDate = FormBirthDate.SelectedDate.Value,
                    SportsSectionId = section.Id,
                    TrainerId = trainer.Id,
                    Phone = string.IsNullOrWhiteSpace(FormPhone.Text) ? null : FormPhone.Text.Trim(),
                    JoinedAt = DateTime.Now
                };
                _db.Members.Add(member);
            }
            else
            {
                // Редагування
                _editingMember.FullName = FormFullName.Text.Trim();
                _editingMember.BirthDate = FormBirthDate.SelectedDate.Value;
                _editingMember.SportsSectionId = section.Id;
                _editingMember.TrainerId = trainer.Id;
                _editingMember.Phone = string.IsNullOrWhiteSpace(FormPhone.Text) ? null : FormPhone.Text.Trim();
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

        private void OpenForm(Member? member)
        {
            var sections = _db.SportsSections.OrderBy(s => s.Name).ToList();
            FormSection.ItemsSource = sections;

            if (member is null)
            {
                // Режим додавання
                PanelTitle.Text = "Новий учасник";
                FormFullName.Text = string.Empty;
                FormBirthDate.SelectedDate = null;
                FormSection.SelectedItem = null;
                FormTrainer.ItemsSource = null;
                FormPhone.Text = string.Empty;
                FormEmail.Text = string.Empty;
            }
            else
            {
                // Режим редагування
                PanelTitle.Text = "Редагування";
                FormFullName.Text = member.FullName;
                FormBirthDate.SelectedDate = member.BirthDate;
                FormSection.SelectedItem = sections.FirstOrDefault(s => s.Id == member.SportsSectionId);

                var trainers = _db.Trainers
                    .Where(t => t.SportsSectionId == member.SportsSectionId)
                    .OrderBy(t => t.FullName)
                    .ToList();
                FormTrainer.ItemsSource = trainers;
                FormTrainer.SelectedItem = trainers.FirstOrDefault(t => t.Id == member.TrainerId);

                FormPhone.Text = member.Phone ?? string.Empty;
            }

            ShowFormPanel();
        }

        private void FormSection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FormSection.SelectedItem is not SportsSection section) return;

            var trainers = _db.Trainers
                .Where(t => t.SportsSectionId == section.Id)
                .OrderBy(t => t.FullName)
                .ToList();

            FormTrainer.ItemsSource = trainers;
            FormTrainer.SelectedItem = null;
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
            InfoFullName.Text = InfoBirthDate.Text = InfoAge.Text =
            InfoSection.Text = InfoTrainer.Text = InfoPhone.Text =
            InfoEmail.Text = InfoJoinedAt.Text = string.Empty;
        }
    }
}
