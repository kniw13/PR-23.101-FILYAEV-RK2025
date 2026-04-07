using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR_23._101_Filyaev_var3.Entities;

namespace PR_23._101_Filyaev_var3
{
    public partial class MainWindow : Window
    {
        private RK_Entities _db;
        private List<Discipline> allDisciplines; // все дисциплины, загруженные один раз

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _db = new RK_Entities();
            // Загружаем все дисциплины из БД 
            allDisciplines = _db.Discipline.ToList();
            // Показываем все дисциплины в DataGrid
            LoadData.ItemsSource = allDisciplines;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            _db?.Dispose();
        }

        // Обработчик кнопки «Поиск» – фильтрация и сортировка в памяти
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (allDisciplines == null) return;

            // Работаем с копией данных в памяти
            var results = allDisciplines.AsEnumerable();

            // Фильтрация по названию
            string searchText = SearchTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                results = results.Where(d => d.Title.Contains(searchText));
            }

            // Сортировка
            string selectedSort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (selectedSort)
            {
                case "По возрастанию названия":
                    results = results.OrderBy(d => d.Title);
                    break;
                case "По убыванию названия":
                    results = results.OrderByDescending(d => d.Title);
                    break;
                default:
                    results = results.OrderBy(d => d.IdDiscipline);
                    break;
            }

            var filteredList = results.ToList();
            LoadData.ItemsSource = filteredList;

            // Сообщение, если ничего не найдено
            if (!filteredList.Any())
            {
                MessageBox.Show("Дисциплины по заданному названию не найдены.",
                                "Результаты поиска",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
        }
    }
}