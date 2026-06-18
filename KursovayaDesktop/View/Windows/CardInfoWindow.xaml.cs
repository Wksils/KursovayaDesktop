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
    /// Логика взаимодействия для CardInfoWindow.xaml
    /// </summary>
    public partial class CardInfoWindow : Window
    {
        public TechCard TechCard { get; set; }
        private CardService service;
        public List<TechStep> Steps { get; set; }
        private CardViewModel viewModel;
        public CardInfoWindow(TechCard card, CardViewModel cardViewModel)
        {
            InitializeComponent();
            TechCard = card;
            viewModel = cardViewModel;
            service = new CardService();
            Steps = Task.Run(() => service.GetSteps(card.CardId)).Result;
            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            viewModel.ArchiveCommand.Execute(TechCard);
            Close();
        }
    }
}
