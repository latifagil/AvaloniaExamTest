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
using System.Threading.Tasks;

namespace CafeAvalonia.Views
{
    // Вспомогательный класс для отображения элементов корзины
    public class CartItemDisplay : Cart
    {
        public Dish Dish { get; set; } = null!; // Добавлено для доступа к информации о блюде
        public decimal TotalPrice => Quantity * Dish.Price;
    }

    public partial class CartView : UserControl
    {
        private readonly AppDbContext _context;
        public ObservableCollection<CartItemDisplay> CartItems { get; set; }
        public decimal TotalOrderAmount { get; set; }
        public bool HasItems => CartItems.Any();

        public CartView()
        {
            InitializeComponent();
            _context = new AppDbContext();
            CartItems = new ObservableCollection<CartItemDisplay>();
            this.DataContext = this;

            LoadCartItems();
        }

        private async void LoadCartItems()
        {
            if (!AuthService.IsLoggedIn)
            {
                await MessageBox.Show((Window)this.Parent, "Внимание", "Пожалуйста, войдите, чтобы просмотреть корзину.", true);
                Dispatcher.UIThread.Invoke(() => CartItems.Clear());
                UpdateTotalAmount();
                return;
            }

            try
            {
                var cartData = await _context.Carts
                                             .Where(c => c.UserId == AuthService.CurrentUser!.Id)
                                             .Include(c => c.Dish)
                                             .ToListAsync();

                Dispatcher.UIThread.Invoke(() =>
                {
                    CartItems.Clear();
                    foreach (var item in cartData)
                    {
                        CartItems.Add(new CartItemDisplay
                        {
                            Id = item.Id,
                            UserId = item.UserId,
                            DishId = item.DishId,
                            Quantity = item.Quantity,
                            AddedAt = item.AddedAt,
                            Dish = item.Dish // Присваиваем объект Dish
                        });
                    }
                    UpdateTotalAmount();
                });
            }
            catch (Exception ex)
            {
                await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось загрузить корзину: {ex.Message}", true);
            }
        }

        private void UpdateTotalAmount()
        {
            TotalOrderAmount = CartItems.Sum(item => item.TotalPrice);
            // Принудительное обновление UI для TotalAmountTextBlock и CheckoutButton.IsEnabled
            this.FindControl<TextBlock>("TotalAmountTextBlock")!.Text = TotalOrderAmount.ToString("C0") + " руб.";
            this.FindControl<Button>("CheckoutButton")!.IsEnabled = HasItems;
            this.FindControl<TextBlock>("EmptyCartMessage")!.IsVisible = !HasItems;
        }

        private async void IncreaseQuantity_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartItemId)
            {
                try
                {
                    var cartItem = await _context.Carts.FindAsync(cartItemId);
                    if (cartItem != null)
                    {
                        cartItem.Quantity++;
                        await _context.SaveChangesAsync();
                        LoadCartItems(); // Перезагрузить для обновления UI
                    }
                }
                catch (Exception ex)
                {
                    await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось увеличить количество: {ex.Message}", true);
                }
            }
        }

        private async void DecreaseQuantity_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartItemId)
            {
                try
                {
                    var cartItem = await _context.Carts.FindAsync(cartItemId);
                    if (cartItem != null && cartItem.Quantity > 1)
                    {
                        cartItem.Quantity--;
                        await _context.SaveChangesAsync();
                        LoadCartItems(); // Перезагрузить для обновления UI
                    }
                    else if (cartItem != null && cartItem.Quantity == 1)
                    {
                       
                        if (await MessageBox.Show((Window)this.Parent, "Удалить блюдо?", "Количество станет 0. Удалить блюдо из корзины?", false) == "OK")
                        {
                            await RemoveCartItem(cartItem);
                        }
                    }
                }
                catch (Exception ex)
                {
                    await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось уменьшить количество: {ex.Message}", true);
                }
            }
        }

        private async void RemoveFromCart_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int cartItemId)
            {
                var cartItem = await _context.Carts.FindAsync(cartItemId);
                if (cartItem != null)
                {
                    await RemoveCartItem(cartItem);
                }
            }
        }

        private async Task RemoveCartItem(Cart cartItem)
        {
            try
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
                LoadCartItems(); // Перезагрузить для обновления UI
            }
            catch (Exception ex)
            {
                await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось удалить блюдо из корзины: {ex.Message}", true);
            }
        }

        private async void CheckoutButton_Click(object? sender, RoutedEventArgs e)
        {
            if (!AuthService.IsLoggedIn || !CartItems.Any())
            {
                await MessageBox.Show((Window)this.Parent, "Внимание", "Ваша корзина пуста или вы не вошли в систему.", true);
                return;
            }

            var checkoutWindow = new CheckoutWindow();
            checkoutWindow.LoadPaymentCards(AuthService.CurrentUser!.Id);
            checkoutWindow.TotalAmount = TotalOrderAmount; // Передаем общую сумму

            var result = await checkoutWindow.ShowDialog<bool>((Window)this.Parent);

            if (result)
            {
                // Заказ успешно оформлен, очищаем корзину и перезагружаем
                await ClearUserCart(AuthService.CurrentUser!.Id);
                await MessageBox.Show((Window)this.Parent, "Заказ оформлен", "Ваш заказ успешно оформлен!");
                LoadCartItems(); // Перезагрузить корзину
            }
        }

        private async Task ClearUserCart(int userId)
        {
            try
            {
                var userCartItems = await _context.Carts.Where(c => c.UserId == userId).ToListAsync();
                _context.Carts.RemoveRange(userCartItems);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await MessageBox.Show((Window)this.Parent, "Ошибка", $"Не удалось очистить корзину: {ex.Message}", true);
            }
        }
    }
}