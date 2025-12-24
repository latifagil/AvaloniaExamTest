using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CafeAvalonia.Data;
using CafeAvalonia.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq; // Для debounce
using System.Threading.Tasks;

namespace CafeAvalonia.Views
{
    public partial class MenuView : UserControl
    {
        private readonly AppDbContext _context;
        private ObservableCollection<Dish> _allDishes;
        public ObservableCollection<Dish> FilteredDishes { get; set; }
        public ObservableCollection<DishCategory> Categories { get; set; }

        // Свойства для фильтрации
        public decimal MinPrice { get; set; } = 0;
        public decimal MaxPrice { get; set; } = 10000; // Установите разумный максимум

        public MenuView()
        {
            InitializeComponent();
            _context = new AppDbContext();
            _allDishes = new ObservableCollection<Dish>();
            FilteredDishes = new ObservableCollection<Dish>();
            Categories = new ObservableCollection<DishCategory>();
            this.DataContext = this;

            LoadData();

            // Debounce для NumericUpDowns
            MinPriceFilter.GetObservable(NumericUpDown.ValueProperty)
                          .Select(v => (decimal)(v ?? 0))
                          .Throttle(TimeSpan.FromMilliseconds(300))
                          .Subscribe(_ =>
                          {
                              MinPrice = (decimal)MinPriceFilter.Value;
                              ApplyFilters();
                          });

            MaxPriceFilter.GetObservable(NumericUpDown.ValueProperty)
                          .Select(v => (decimal)(v ?? 0))
                          .Throttle(TimeSpan.FromMilliseconds(300))
                          .Subscribe(_ =>
                          {
                              MaxPrice = (decimal)MaxPriceFilter.Value;
                              ApplyFilters();
                          });
        }

        private async void LoadData()
        {
            try
            {
                // Загрузка блюд
                var dishes = await _context.Dishes.Include(d => d.Category).ToListAsync();
                _allDishes.Clear();
                foreach (var dish in dishes)
                {
                    _allDishes.Add(dish);
                }

                // Загрузка категорий
                var categories = await _context.DishCategories.ToListAsync();
                Categories.Clear();
                Categories.Add(new DishCategory { Id = 0, Name = "Все категории" }); // Добавляем опцию "Все"
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }
                CategoryFilterComboBox.ItemsSource = Categories;
                CategoryFilterComboBox.SelectedIndex = 0; // Выбрать "Все категории" по умолчанию

                ApplyFilters(); // Применяем фильтры после загрузки данных
            }
            catch (Exception ex)
            {
                await MessageBox.Show((Window)this.Parent, "Ошибка загрузки данных", $"Не удалось загрузить данные меню: {ex.Message}", true);
            }
        }

        private void ApplyFilters()
        {
            var query = _allDishes.AsQueryable();

            // Поиск по тексту
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                string searchText = SearchTextBox.Text.ToLower();
                query = query.Where(d => d.Name.ToLower().Contains(searchText) ||
                                         (d.Description != null && d.Description.ToLower().Contains(searchText)));
            }

            // Фильтр по категории
            if (CategoryFilterComboBox.SelectedItem is DishCategory selectedCategory && selectedCategory.Id != 0)
            {
                query = query.Where(d => d.CategoryId == selectedCategory.Id);
            }

            // Фильтр по цене
            query = query.Where(d => d.Price >= MinPrice && d.Price <= MaxPrice);

            // Обновляем FilteredDishes в UI потоке
            Dispatcher.UIThread.Invoke(() =>
            {
                FilteredDishes.Clear();
                foreach (var dish in query)
                {
                    FilteredDishes.Add(dish);
                }
            });
        }

        private void SearchTextBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            // Здесь можно добавить debounce, как для NumericUpDown,
            // но для простоты пока вызовем напрямую
            ApplyFilters();
        }

        private void CategoryFilterComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void PriceFilter_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
        {
            // Событие ValueChanged не вызывается напрямую благодаря Observable в конструкторе
            // Но если бы мы его обрабатывали, то здесь бы не было логики, так как она в Subscribe
        }

        private void ResetFiltersButton_Click(object? sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            CategoryFilterComboBox.SelectedIndex = 0;
            MinPrice = 0;
            MaxPrice = 10000;
            MinPriceFilter.Value = MinPrice; // Обновить UI
            MaxPriceFilter.Value = MaxPrice; // Обновить UI
            ApplyFilters();
        }

        private async void OnAddToCartClick(object? sender, RoutedEventArgs e)
        {
            if (AuthService.CurrentUser == null)
            {
                await MessageBox.Show((Window)this.Parent, "Внимание", "Пожалуйста, войдите, чтобы добавить блюда в корзину.", true);
                return;
            }

            if (sender is Button button && button.Tag is int dishId)
            {
                try
                {
                    var existingCartItem = await _context.Carts
                                                         .FirstOrDefaultAsync(c => c.UserId == AuthService.CurrentUser.Id && c.DishId == dishId);

                    if (existingCartItem != null)
                    {
                        existingCartItem.Quantity++;
                    }
                    else
                    {
                        _context.Carts.Add(new Cart
                        {
                            UserId = AuthService.CurrentUser.Id,
                            DishId = dishId,
                            Quantity = 1,
                            AddedAt = DateTime.Now
                        });
                    }

                    await _context.SaveChangesAsync();
                    await MessageBox.Show((Window)this.Parent, "Успех", "Блюдо добавлено в корзину!");
                }
                catch (Exception ex)
                {
                    await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось добавить блюдо в корзину: {ex.Message}", true);
                }
            }
        }
    }
}