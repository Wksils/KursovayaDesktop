using KursovayaDesktop.Models;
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
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        private ProductRow _row;
        private ProdictionViewModel _viewModel;
        public ProductWindow(ProductRow row, ProdictionViewModel viewModel)
        {
            InitializeComponent();
            _row = row;
            _viewModel = viewModel;
            DataContext = row;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ArchiveCommand.Execute(_row.Product);
            Close();
        }

    }
}
