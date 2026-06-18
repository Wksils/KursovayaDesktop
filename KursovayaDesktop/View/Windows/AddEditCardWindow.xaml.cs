using KursovayaDesktop.Models;
using KursovayaDesktop.Services;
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
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditCardWindow : Window
    {
        public TechCard Card { get; set; }
        public List<User> Users { get; set; }
        public List<Product> Products { get; set; }
        private TechCard cardCopy;
        private GetListsService service;
        public AddEditCardWindow(TechCard card)
        {
            InitializeComponent();
            Card = card;
            cardCopy = new TechCard
            {
                CardId = card.CardId,
                ProductId = card.ProductId,
                Version = card.Version,
                Status = card.Status,
                IsActive = card.IsActive,
                ApprovedAt = card.ApprovedAt,
                ApprovedBy = card.ApprovedBy,
                CreatedAt = card.CreatedAt,
                CreatedBy = card.CreatedBy,
                Notes = card.Notes
            };
            btn.Content = Card.CardId != null ? "Сохранить" : "Создать";
            ch1.Visibility = Card.CardId != null ? Visibility.Visible : Visibility.Hidden;
            DataContext = cardCopy;
            service = new GetListsService();
            Users = Task.Run(() => service.GetAllUsers()).Result;
            Products = Task.Run(() => service.GetProducts()).Result;


        }
        private async Task Load()
        {
            List<TechCard> cards = await service.getCards();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            Card.CardId = cardCopy.CardId;
            Card.ProductId = cardCopy.ProductId;
            Card.Version = cardCopy.Version;
            Card.Status = cardCopy.Status;
            Card.IsActive = cardCopy.IsActive;
            Card.ApprovedAt = cardCopy.ApprovedAt;
            Card.ApprovedBy = cardCopy.ApprovedBy;
            Card.CreatedBy = cardCopy.CreatedBy;
            Card.CreatedAt = cardCopy.CreatedAt;
            Card.Notes = cardCopy.Notes;
            DialogResult = true;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            cardCopy.IsActive = true;
        }
        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            cardCopy.IsActive = false;
        }
    }
}
