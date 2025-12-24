using Avalonia.Controls;
using Avalonia.Interactivity;
using CafeAvalonia.Services;
using System;

namespace CafeAvalonia.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupUserRoleVisibility();
            // Подписываемся на событие выхода пользователя, чтобы вернуться на экран входа
            AuthService.UserLoggedOut += OnUserLoggedOut;
            // По умолчанию показываем Меню
            ContentArea.Content = new MenuView();
        }

        private void SetupUserRoleVisibility()
        {
            if (AuthService.IsAdmin)
            {
                AdminMenuItem.IsVisible = true;
            }
            else
            {
                AdminMenuItem.IsVisible = false;
            }
        }

        private void OnUserLoggedOut()
        {
            // Отписываемся, чтобы избежать утечек памяти
            AuthService.UserLoggedOut -= OnUserLoggedOut;
            var loginView = new LoginView();
            loginView.Show();
            this.Close(); // Закрываем MainView
        }

        private void NavigateToMenu_Click(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new MenuView();
        }

        private void NavigateToProfile_Click(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ProfileView();
        }

        private void NavigateToCart_Click(object? sender, RoutedEventArgs e)
        {
            ContentArea.Content = new CartView();
        }

        private void NavigateToAdmin_Click(object? sender, RoutedEventArgs e)
        {
            if (AuthService.IsAdmin)
            {
                ContentArea.Content = new AdminView();
            }
            else
            {
                // Это не должно произойти, если AdminMenuItem невидим, но для безопасности
                MessageBox.Show(this, "Доступ запрещен", "У вас нет прав администратора.", true);
            }
        }

        private void Logout_Click(object? sender, RoutedEventArgs e)
        {
            AuthService.Logout();
        }
    }
}