using KursovayaDesktop.Models;
using KursovayaDesktop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Window
    {
        public Product Product { get; set; }
        private Product _editCopy;
        private ProductService service;
        private GetListsService listsService;
        public List<string> ProductTypes { get; set; } = new() { "порошок", "раствор", "мазь", "сироп", "капсулы", "таблетки" };
        public List<string> ReleaseForms { get; set; } = new() { "банка", "пакет", "туба", "ампула", "флакон", "блистер" };
        public List<string> Statuses { get; set; } = new() { "active", "development"};

        public AddEditProduct(Product product)
        {
            InitializeComponent();
            Product = product;
            _editCopy = new Product
            {
                ProductId = product.ProductId,
                Code = product.Code,
                Name = product.Name,
                ProductType = product.ProductType,
                ReleaseForm = product.ReleaseForm,
                Status = product.Status,
                CreatedAt = product.CreatedAt
            };

            btn.Content = Product.Name != null ? "Сохранить" : "Создать";
            DataContext = _editCopy;
            service = new ProductService();
            listsService = new GetListsService();
            Load();
        }
        private async Task Load()
        {
            List<Product> spisok = await listsService.GetProducts();
        }
        private void btn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_editCopy.Code) || string.IsNullOrEmpty(_editCopy.Name))
            {
                MessageBox.Show("Заполните код и название");
                return;
            }

            Product.Code = _editCopy.Code;
            Product.Name = _editCopy.Name;
            Product.ProductType = _editCopy.ProductType;
            Product.ReleaseForm = _editCopy.ReleaseForm;
            Product.Status = _editCopy.Status;

            DialogResult = true;
        }
    }
}
