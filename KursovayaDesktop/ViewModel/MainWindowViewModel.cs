using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KursovayaDesktop.Models;
using KursovayaDesktop.Services;
using KursovayaDesktop.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace KursovayaDesktop.ViewModel
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private AuthService authService;
        private Window currentWindow;
        [ObservableProperty]
        private User currentUser;
        [ObservableProperty]
        private Page selectedPage;
        public MainWindowViewModel(Window _currentWindow)
        {
            selectedPage = new HomePage();
            selectedPage.DataContext = new HomeViewModel();
            this.currentWindow = _currentWindow;
            authService = new AuthService();
            currentUser = loadCurrentUser();

        }
        private User loadCurrentUser()
        {
            Task<User> task = Task.Run(() => authService.getUser());
            return task.Result;
        }
        [RelayCommand]
        public void HomePage()
        {
            var page = new HomePage();
            OpenPage(page, new HomeViewModel());
        }
        [RelayCommand]
        public void ProductionPage()
        {
            var page = new ProductionPage();
            OpenPage(page, new ProdictionViewModel());
        }
        [RelayCommand]
        public void RecipesRage()
        {
            var page = new RecipesPage();
            OpenPage(page, new RecipeViewModel());
        }
        [RelayCommand]
        public void ReportRage()
        {
            var page = new reportRage();
            OpenPage(page, new ReportViewModel());
        }
        [RelayCommand]
        public void BatchPage()
        {
            var page = new BatchPage(); 
            OpenPage(page, new BatchViewModel());
        }
        [RelayCommand]
        public void CardPage()
        {
            var page = new TechCardPage();
            OpenPage(page, new CardViewModel());
        }
        private void OpenPage(Page page, ObservableObject viewModel)
        {
            SelectedPage = page;
            SelectedPage.DataContext = viewModel;
        }
        [RelayCommand]
        private void Logout()
        {
            var question = MessageBox.Show("Are you sure?", "Logout", MessageBoxButton.YesNo);
            if(question == MessageBoxResult.Yes && currentWindow != null)
            {
                LoginView login = new LoginView();
                login.Show();
                currentWindow.Close();
            } 
        }
    }
}
