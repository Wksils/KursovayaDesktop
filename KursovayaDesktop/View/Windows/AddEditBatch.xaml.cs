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
    /// Логика взаимодействия для AddEditBatch.xaml
    /// </summary>
    public partial class AddEditBatch : Window
    {
        public MaterialBatch Batch { get; set; }
        public MaterialBatch EditCopy { get; set; }
        public List<User> Users { get; set; }
        public List<LabTests> Tests { get; set; }
        public List<RawMaterial> Materials { get; set; }
        public List<UnitsOfMeasure> Uom { get; set; }
        private GetListsService service;
        public AddEditBatch(MaterialBatch batch)
        {
            InitializeComponent();
            Batch = batch;
            EditCopy = new MaterialBatch
            {
                BatchId = batch.BatchId,
                MaterialId = batch.MaterialId,
                BatchNumber = batch.BatchNumber,
                Supplier = batch.Supplier,
                Quantity = batch.Quantity,
                UomId = batch.UomId,
                ManufactureDate = batch.ManufactureDate,
                ExpiryDate = batch.ExpiryDate,
                ReceivedAt = batch.ReceivedAt,
                Status = batch.Status,
                StorageLocation = batch.StorageLocation,
                QaDecision = batch.QaDecision,
                DecisionAt = batch.DecisionAt,
                DecisionBy = batch.DecisionBy,
                DecisionComment = batch.DecisionComment,
                DecisionReason = batch.DecisionReason
            };
            btn.Content = Batch.BatchId != null ? "Сохранить" : "Создать";
            service = new GetListsService();
            Users = Task.Run(() => service.GetAllUsers()).Result;
            Materials = Task.Run(() => service.GetRawMaterials()).Result;
            Uom = Task.Run(() => service.GetUom()).Result;
            Tests = Task.Run(() => service.GetLabTests()).Result
                .Where(t => t.MatBatchId == Batch.BatchId)
                .ToList();

            DataContext = this;
            Load();
        }
        private async Task Load()
        {
            List<MaterialBatch> batches = await service.GetMaterialBatches();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Batch.BatchId = EditCopy.BatchId;
            Batch.MaterialId = EditCopy.MaterialId;
            Batch.BatchNumber = EditCopy.BatchNumber;
            Batch.Supplier = EditCopy.Supplier;
            Batch.Quantity = EditCopy.Quantity;
            Batch.UomId = EditCopy.UomId;
            Batch.ManufactureDate = EditCopy.ManufactureDate;
            Batch.ExpiryDate = EditCopy.ExpiryDate;
            Batch.ReceivedAt = EditCopy.ReceivedAt;
            Batch.Status = EditCopy.Status;
            Batch.StorageLocation = EditCopy.StorageLocation;
            Batch.QaDecision = EditCopy.QaDecision;
            Batch.DecisionAt = EditCopy.DecisionAt;
            Batch.DecisionBy = EditCopy.DecisionBy;
            Batch.DecisionComment = EditCopy.DecisionComment;
            Batch.DecisionReason = EditCopy.DecisionReason; 

            DialogResult = true;
        }
        public DateTime? ManufactureDateProxy
        {
            get => EditCopy.ManufactureDate.HasValue
                ? EditCopy.ManufactureDate.Value.ToDateTime(TimeOnly.MinValue)
                : null;
            set => EditCopy.ManufactureDate = value.HasValue
                ? DateOnly.FromDateTime(value.Value)
                : null;
        }
        public DateTime? ExpiryDateProxy
        {
            get => EditCopy.ExpiryDate.HasValue
                ? EditCopy.ExpiryDate.Value.ToDateTime(TimeOnly.MinValue)
                : null;
            set => EditCopy.ExpiryDate = value.HasValue
                ? DateOnly.FromDateTime(value.Value)
                : null;
        }
        private void EditTest_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var test = (LabTests)button.Tag;

            var window = new AddEditTest(test);
            if (window.ShowDialog() == true)
            {
                RefreshTests();
            }
        }
        private void RefreshTests()
        {
            var allTests = Task.Run(() => service.GetLabTests()).Result;
            Tests = allTests.Where(t => t.MatBatchId == Batch.BatchId).ToList();

            testsListView.ItemsSource = null;
            testsListView.ItemsSource = Tests;
        }
    }
}
