using KursovayaDesktop.Models.ReportRow;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        private string _reportType;
        private object _data;
        public ReportWindow(string title, string reportType, object data)
        {
            InitializeComponent();
            Title = title;
            _reportType = reportType;
            _data = data;
            SetupTable();
        }
        private void SetupTable()
        {
            switch (_reportType)
            {
                case "batch":
                    var batchData = (List<BatchRecortRow>)_data;
                    dataGrid.ItemsSource = batchData;
                    break;
                case "deviation":
                    dataGrid.ItemsSource = (List<DeviationReportRow>)_data;
                    break;
                case "recipe":
                    dataGrid.ItemsSource = (List<RecipeReportRow>)_data;
                    break;
                case "lab":
                    dataGrid.ItemsSource = (List<LabBlockReportRow>)_data;
                    break;
                case "extruder":
                    dataGrid.ItemsSource = (List<ExtruderReportRow>)_data;
                    break;
            }
        }
        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV файл (*.csv)|*.csv",
                FileName = $"report_{DateTime.Today:yyyy-MM-dd}.csv"
            };
            if (dialog.ShowDialog() != true) return;
            var sb = new StringBuilder();
            switch (_reportType)
            {
                case "batch":
                    sb.AppendLine("Номер партии;Продукт;Дата;Статус;Отклонения;Решение лаб.");
                    foreach (var r in (List<BatchRecortRow>)_data)
                        sb.AppendLine($"{r.BatchNumber};{r.ProductName};{r.CreatedAt};{r.Status};{r.HasDeviations};{r.QaDecision}");
                    break;
                case "deviation":
                    sb.AppendLine("Партия;Шаг;Фактические параметры;Статус");
                    foreach (var r in (List<DeviationReportRow>)_data)
                        sb.AppendLine($"{r.BatchNumber};{r.StepName};{r.ActualParams};{r.Status}");
                    break;
                case "recipe":
                    sb.AppendLine("Продукт;Версия рецептуры;Кол-во партий;Объём");
                    foreach (var r in (List<RecipeReportRow>)_data)
                        sb.AppendLine($"{r.ProductName};{r.RecipeVersion};{r.BatchCount};{r.TotalVolume}");
                    break;
                case "lab":
                    sb.AppendLine("Партия;Продукт;Дата блокировки;Причина;Ответственный");
                    foreach (var r in (List<LabBlockReportRow>)_data)
                        sb.AppendLine($"{r.BatchNumber};{r.ProductName};{r.DecisionAt};{r.ResultsText};{r.ResponsibleName}");
                    break;
                case "extruder":
                    sb.AppendLine("Партия;Зона;Параметр;Плановое;Фактическое;Отклонение;Время;Тип");
                    foreach (var r in (List<ExtruderReportRow>)_data)
                        sb.AppendLine($"{r.BatchNumber};{r.Zone};{r.ParameterName};{r.TargetValue};{r.ActualValue};{r.Deviation};{r.RecordedAt};{r.EventType}");
                    break;
            }
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Файл сохранён!");
        }
    }
}
