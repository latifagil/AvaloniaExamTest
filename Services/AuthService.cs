using CafeAvalonia.Data;
using System;

namespace CafeAvalonia.Services
{
    public static class AuthService
    {
        public static User? CurrentUser { get; private set; }
        public static Login? CurrentLogin { get; private set; }
        public static bool IsAdmin => CurrentUser?.Role?.Name == "admin";
        public static bool IsLoggedIn => CurrentUser != null;

        public static event Action? UserLoggedIn;
        public static event Action? UserLoggedOut;

        public static void Login(User user, Login login)
        {
            CurrentUser = user;
            CurrentLogin = login;
            UserLoggedIn?.Invoke();
        }

        public static void Logout()
        {
            CurrentUser = null;
            CurrentLogin = null;
            UserLoggedOut?.Invoke();
        }
    }
}