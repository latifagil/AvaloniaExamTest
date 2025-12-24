using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CafeAvalonia.Data;
using Npgsql;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CafeAvalonia;

public partial class RegisterView : Window
{
    public RegisterView()
    {
        InitializeComponent();
    }

    private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
    {
        string name = NameBox.Text?.Trim() ?? "";
        string surname = SurnameBox.Text?.Trim() ?? "";
        string phone = PhoneBox.Text?.Trim() ?? "";
        string email = MailBox.Text?.Trim() ?? "";
        string username = LoginBox.Text?.Trim() ?? "";
        string password = PasswordBox.Text ?? "";
        string confirmPassword = ConfirmPasswordBox.Text ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(surname) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            await ShowMessageBox("Ошибка", "Пожалуйста, заполните все поля");
            return;
        }

        if (password != confirmPassword)
        {
            await ShowMessageBox("Ошибка", "Пароли не совпадают");
            return;
        }

        if (password.Length < 4)
        {
            await ShowMessageBox("Ошибка", "Пароль должен содержать минимум 4 символа");
            return;
        }

        if (!IsValidEmail(email))
        {
            await ShowMessageBox("Ошибка", "Введите корректный email адрес");
            return;
        }

        try
        {           
            using var db = new AppDbContext();

            var user = new User { FirstName = name, LastName = surname, Email = email, Phone = phone };
            db.Users.Add(user);
            await db.SaveChangesAsync(); 

            db.Logins.Add(new Login
            {
                Username = username,
                PasswordHash = password,
                UserId = user.Id,
            });

            await db.SaveChangesAsync(); 
        }
        catch (NpgsqlException ex)
        {
            await ShowMessageBox("Ошибка базы данных", $"Ошибка при работе с базой данных: {ex.Message}");
        }
        catch (Exception ex)
        {
            await ShowMessageBox("Ошибка", $"Произошла непредвиденная ошибка: {ex.Message}");
        }
    }

    private void BackToLoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginView();
        loginWindow.Show();
        this.Close();
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task ShowMessageBox(string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(15),
                Children =
                {
                    new TextBlock {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                    },
                    new Button
                    {
                        Content = "OK",
                        Width = 80,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Margin = new Thickness(0, 15, 0, 0)
                    }
                }
            }
        };

        var okButton = (Button)((StackPanel)dialog.Content).Children[1];
        okButton.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(this);
    }
}