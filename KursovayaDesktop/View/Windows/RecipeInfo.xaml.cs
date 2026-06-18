using KursovayaDesktop.Models;
using KursovayaDesktop.Services;
using KursovayaDesktop.ViewModel;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace KursovayaDesktop.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для RecipeInfo.xaml
    /// </summary>
    public partial class RecipeInfo : Window
    {
        public Recipe Recipe { get; set; }
        private RecipeService service;
        public List<RecipeComponent> Components { get; set; }
        private RecipeViewModel viewModel;
        public RecipeInfo(Recipe recipe, RecipeViewModel recipeView)
        {
            InitializeComponent();
            Recipe = recipe;
            viewModel = recipeView;
            service = new RecipeService();
            Components = Task.Run(() => service.GetComponents(recipe.RecipeId ?? 0)).Result;
            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            viewModel.ArchiveCommand.Execute(Recipe);
            Close();
        }
    }
}
