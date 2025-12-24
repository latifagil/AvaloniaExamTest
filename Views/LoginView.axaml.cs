using Avalonia.Controls;
using Avalonia.Interactivity;
using BCrypt.Net; // Для хеширования паролей
using CafeAvalonia.Data;
using CafeAvalonia.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CafeAvalonia.Views
{
    public partial class LoginView : Window
    {
        private readonly AppDbContext _context;

        public LoginView()
        {
            InitializeComponent();
            _context = new AppDbContext();
        }

        private void ShowRegistrationForm_Click(object? sender, RoutedEventArgs e)
        {
            LoginFormPanel.IsVisible = false;
            RegistrationFormPanel.IsVisible = true;
            ClearRegistrationForm();
            this.Height = 750; // Увеличиваем высоту для формы регистрации
        }

        private void ShowLoginForm_Click(object? sender, RoutedEventArgs e)
        {
            RegistrationFormPanel.IsVisible = false;
            LoginFormPanel.IsVisible = true;
            ClearLoginForm();
            this.Height = 650; // Возвращаем высоту
        }

        private void ClearLoginForm()
        {
            LoginUsernameTextBox.Text = string.Empty;
            LoginPasswordTextBox.Text = string.Empty;
        }

        private void ClearRegistrationForm()
        {
            RegFirstNameTextBox.Text = string.Empty;
            RegLastNameTextBox.Text = string.Empty;
            RegPhoneTextBox.Text = string.Empty;
            RegEmailTextBox.Text = string.Empty;
            RegUsernameTextBox.Text = string.Empty;
            RegPasswordTextBox.Text = string.Empty;
            RegConfirmPasswordTextBox.Text = string.Empty;
        }

        private async void LoginButton_Click(object? sender, RoutedEventArgs e)
        {
            string username = LoginUsernameTextBox.Text?.Trim() ?? string.Empty;
            string password = LoginPasswordTextBox.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await MessageBox.Show(this, "Ошибка входа", "Пожалуйста, введите логин/email и пароль.", true);
                return;
            }

            var login = await _context.Logins
                                      .Include(l => l.User)
                                          .ThenInclude(u => u.Role)
                                      .FirstOrDefaultAsync(l => l.Username == username || l.User.Email == username);

            if (login == null)
            {
                await MessageBox.Show(this, "Ошибка входа", "Неверный логин или пароль.", true);
                return;
            }

            // В соответствии с ТЗ, НЕ хэшируем пароль для сравнения.
            // В реальном приложении: BCrypt.Net.BCrypt.Verify(password, login.PasswordHash)
            if (login.PasswordHash != password)
            {
                await MessageBox.Show(this, "Ошибка входа", "Неверный логин или пароль.", true);
                return;
            }

            AuthService.Login(login.User, login);

            // Открываем главное окно
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close(); // Закрываем окно входа
        }

        private async void RegisterButton_Click(object? sender, RoutedEventArgs e)
        {
            string firstName = RegFirstNameTextBox.Text?.Trim() ?? string.Empty;
            string lastName = RegLastNameTextBox.Text?.Trim() ?? string.Empty;
            string phone = RegPhoneTextBox.Text?.Trim() ?? string.Empty;
            string email = RegEmailTextBox.Text?.Trim() ?? string.Empty;
            string username = RegUsernameTextBox.Text?.Trim() ?? string.Empty;
            string password = RegPasswordTextBox.Text ?? string.Empty;
            string confirmPassword = RegConfirmPasswordTextBox.Text ?? string.Empty;

            // Валидация
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                await MessageBox.Show(this, "Ошибка регистрации", "Пожалуйста, заполните все обязательные поля.", true);
                return;
            }

            if (password != confirmPassword)
            {
                await MessageBox.Show(this, "Ошибка регистрации", "Пароли не совпадают.", true);
                return;
            }

            // Проверка на уникальность email и username
            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                await MessageBox.Show(this, "Ошибка регистрации", "Пользователь с таким Email уже существует.", true);
                return;
            }
            if (await _context.Logins.AnyAsync(l => l.Username == username))
            {
                await MessageBox.Show(this, "Ошибка регистрации", "Пользователь с таким логином уже существует.", true);
                return;
            }

            var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "user");
            if (userRole == null)
            {
                await MessageBox.Show(this, "Ошибка БД", "Роль 'user' не найдена в базе данных.", true);
                return;
            }

            // Создаем нового пользователя
            var newUser = new User
            {
                FirstName = firstName,
                LastName = string.IsNullOrEmpty(lastName) ? null : lastName,
                Phone = string.IsNullOrEmpty(phone) ? null : phone,
                Email = email,
                RoleId = userRole.Id,
                CreatedAt = System.DateTime.Now
            };

            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync(); // Сначала сохраняем пользователя, чтобы получить Id

            // Создаем логин для пользователя
            // В соответствии с ТЗ, НЕ хэшируем пароль.
            // В реальном приложении: string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var newLogin = new Login
            {
                UserId = newUser.Id,
                Username = username,
                PasswordHash = password, // Сохраняем как есть
                IsActive = true,
                CreatedAt = System.DateTime.Now
            };

            await _context.Logins.AddAsync(newLogin);
            await _context.SaveChangesAsync();

            await MessageBox.Show(this, "Успешная регистрация", "Аккаунт успешно создан! Теперь вы можете войти.");
            ShowLoginForm_Click(sender, e); // Возвращаемся на форму входа
        }
    }
}