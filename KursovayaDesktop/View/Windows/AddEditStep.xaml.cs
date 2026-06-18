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
    /// Логика взаимодействия для AddEditStep.xaml
    /// </summary>
    public partial class AddEditStep : Window
    {
        public TechStep TechStep { get; set; }
        public List<Equipment> Equipment;
        private TechStep editCopy;
        private CardService service;
        private GetListsService listsService;
        public AddEditStep(TechStep techStep)
        {
            InitializeComponent();
            TechStep = techStep;
            editCopy = new TechStep
            {
                StepId = editCopy.StepId,
                CardId = editCopy.CardId,
                StepNumber = editCopy.StepNumber,
                Name = editCopy.Name,
                Description = editCopy.Description,
                EquipmentId = editCopy.EquipmentId,
                DurationMin = editCopy.DurationMin,
                IsCritical = editCopy.IsCritical,
                ParamsNote = editCopy.ParamsNote
            };
            btn.Content = TechStep.Name != null ? "Сохранить" : "Создать";
            Equipment = Task.Run(() => listsService.GetEquipment()).Result;
            DataContext = editCopy;
            service = new CardService();
            listsService = new GetListsService();
            Load();
        }
        private async Task Load()
        {
            List<TechStep> spisok = await listsService.GetStep();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            TechStep.StepId = editCopy.StepId;
            TechStep.CardId = editCopy.CardId;
            TechStep.StepNumber = editCopy.StepNumber;
            TechStep.Name = editCopy.Name;
            TechStep.Description = editCopy.Description;
            TechStep.EquipmentId = editCopy.EquipmentId;
            TechStep.DurationMin = editCopy.DurationMin;
            TechStep.IsCritical = editCopy.IsCritical;
            TechStep.ParamsNote = editCopy.ParamsNote;
            DialogResult = true;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            editCopy.IsCritical = true;
        }
        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            editCopy.IsCritical = false;
        }
    }
}
