using pasmispr6.Model;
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

namespace pasmispr6.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class AccountantWindow : Window
    {
        private Clientse selectedClient = null;
        private List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
        private decimal totalAmount = 0;
        public class InvoiceItem
        {
            public string Date { get; set; }
            public string CaseCode { get; set; }
            public string ServiceName { get; set; }
            public string Cost { get; set; }
            public decimal CostValue { get; set; }
        }
        public AccountantWindow()
        {
            InitializeComponent();
            {
                txtAccountantName.Text = App.currentUser.FullName;
            }

            dpStart.SelectedDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dpEnd.SelectedDate = DateTime.Now;
        }
        private void TxtSearchClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = txtSearchClient.Text.Trim();
            if (search.Length < 3)
            {
                selectedClient = null;
                txtClientInfo.Text = "Введите минимум 3 символа";
                txtClientPhone.Text = "";
                txtClientEmail.Text = "";
                invoiceItems.Clear();
                dgServices.ItemsSource = null;
                txtTotal.Text = "0.00 руб.";
                return;
            }

            selectedClient = App.context.Clientse
                .AsNoTracking()
                .FirstOrDefault(c => c.FullName != null &&
                                     c.FullName.ToLower().Contains(search.ToLower()));

            if (selectedClient != null)
            {
                txtClientInfo.Text = selectedClient.FullName;
                txtClientPhone.Text = "Тел: " + selectedClient.Phone;
                txtClientEmail.Text = "Email: " + selectedClient.Email;

                LoadServicesForClient();
            }
            else
            {
                txtClientInfo.Text = "Клиент не найден";
                txtClientPhone.Text = "";
                txtClientEmail.Text = "";
                invoiceItems.Clear();
                dgServices.ItemsSource = null;
                txtTotal.Text = "0.00 руб.";
            }
        }
        private void LoadServicesForClient()
        {
            if (selectedClient == null) return;
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null) return;

            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value;

            var rawData = (from order in App.context.Orderse.AsNoTracking()
                           join os in App.context.OrderServicese.AsNoTracking()
                               on order.Id equals os.OrderId
                           join service in App.context.Servicese.AsNoTracking()
                               on os.ServiceCode equals service.Code into serviceGroup
                           from service in serviceGroup.DefaultIfEmpty()
                           where order.ClientId == selectedClient.Id
                                 && order.CreationDate >= start
                                 && order.CreationDate <= end
                                 && order.Status != "Archived"
                                 && os.Status == "Completed"
                                 && os.Cost != null
                           select new
                           {
                               order.CreationDate,
                               order.CaseCode,
                               ServiceName = service.Name,
                               os.ServiceCode,
                               os.Cost
                           }).ToList();

            invoiceItems = rawData.Select(x => new InvoiceItem
            {
                Date = x.CreationDate.HasValue
                    ? x.CreationDate.Value.ToString("dd.MM.yyyy")
                    : "не указана",
                CaseCode = x.CaseCode,
                ServiceName = !string.IsNullOrEmpty(x.ServiceName)
                    ? x.ServiceName
                    : "Услуга №" + x.ServiceCode,
                Cost = x.Cost.Value.ToString("0.00") + " руб.",
                CostValue = x.Cost.Value
            }).ToList();

            totalAmount = invoiceItems.Sum(i => i.CostValue);

            dgServices.ItemsSource = invoiceItems;
            txtTotal.Text = totalAmount.ToString("0.00") + " руб.";
        }
        private void report_Click(object sender, RoutedEventArgs e)
        {
            if (selectedClient == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            LoadServicesForClient();

            if (invoiceItems.Count == 0)
            {
                MessageBox.Show("За выбранный период услуг не найдено!");
                return;
            }

            MessageBox.Show("Счет сформирован! Итого: " + totalAmount.ToString("0.00") + " руб.");
        }

        private void LogUot_Click(object sender, RoutedEventArgs e)
        {
            App.currentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void scv_Click(object sender, RoutedEventArgs e)
        {
            if (invoiceItems.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!");
                return;
            }

            try
            {
                string fileName = "Отчет_" + DateTime.Now.ToString("ddMMyyyy") + ".csv";
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) +
                             "\\" + fileName;

                using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
                {
                    writer.WriteLine("Дата;Код кейса;Услуга;Стоимость");

                    foreach (InvoiceItem item in invoiceItems)
                    {
                        writer.WriteLine(item.Date + ";" + item.CaseCode + ";" +
                                        item.ServiceName + ";" + item.CostValue.ToString("0.00"));
                    }

                    writer.WriteLine(";;;;ИТОГО;" + totalAmount.ToString("0.00"));
                }

                MessageBox.Show("CSV файл сохранен на рабочий стол: " + fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message);
            }
        }

        private void pdf_Click(object sender, RoutedEventArgs e)
        {
            if (invoiceItems.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения!");
                return;
            }

            try
            {
                string fileName = "Счет_" + selectedClient.FullName.Replace(" ", "_") +
                                 "_" + DateTime.Now.ToString("ddMMyyyy") + ".txt";
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) +
                             "\\" + fileName;

                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("СЧЕТ НА ОПЛАТУ");
                    writer.WriteLine("Пункт сбора опасных отходов 'Не навреди'");
                    writer.WriteLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy"));
                    writer.WriteLine("");
                    writer.WriteLine("Клиент: " + selectedClient.FullName);
                    writer.WriteLine("Телефон: " + selectedClient.Phone);
                    writer.WriteLine("Период: " + dpStart.SelectedDate.Value.ToString("dd.MM.yyyy") +
                                    " - " + dpEnd.SelectedDate.Value.ToString("dd.MM.yyyy"));
                    writer.WriteLine("");
                    writer.WriteLine("Услуги:");
                    writer.WriteLine("----------------------------------------");

                    foreach (InvoiceItem item in invoiceItems)
                    {
                        writer.WriteLine(item.Date + " | " + item.CaseCode + " | " +
                                        item.ServiceName + " | " + item.Cost);
                    }

                    writer.WriteLine("----------------------------------------");
                    writer.WriteLine("ИТОГО: " + totalAmount.ToString("0.00") + " руб.");
                }

                MessageBox.Show("Счет сохранен на рабочий стол: " + fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
    }

