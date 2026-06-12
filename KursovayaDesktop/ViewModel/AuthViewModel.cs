using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KursovayaDesktop.Models;
using KursovayaDesktop.Services;
using KursovayaDesktop.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace KursovayaDesktop.ViewModel
{
    public partial class AuthViewModel : ObservableObject 
    {
        private readonly AuthService service;
        [ObservableProperty]
        private string login;
        [ObservableProperty]
        private string password;
        [ObservableProperty]
        private LoginView window;
        public AuthViewModel(LoginView _window)
        {
            service = new AuthService();
            window = _window;
        }
        [RelayCommand]
        public async Task Auth(object parametr)
        {
            SignInUser user = new SignInUser();
            user.Login = login;
            user.Password = (parametr as PasswordBox)!.Password;
            Responce response = await service.SignIn(user);
            if (response != null)
            {
                MainWindow main = new MainWindow();
                main.Show();
                window.Close();
            }
            else MessageBox.Show("Неверный логин или пароль");
        }
    }
}
