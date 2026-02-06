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
    /// Логика взаимодействия для ReportsWindow.xaml
    /// </summary>
    public partial class ReportsWindow : Window
    {
        public ReportsWindow()
        {
            InitializeComponent();
      
        }

        

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (cmbReportType.SelectedIndex == 0)
            {
                GenerateServicesReport();
            }
            else if (cmbReportType.SelectedIndex == 1)
            {
                GenerateQualityControlReport();
            }
            else if (cmbReportType.SelectedIndex == 2)
            {
                GenerateWorkTimeReport();
            }
        }

        private void GenerateServicesReport()
        {
            List<ServicesReportItem> list = new List<ServicesReportItem>();
            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value;

            decimal totalSum = 0;
            int totalCount = 0;

            foreach (Servicese service in App.context.Servicese)
            {
                int count = 0;
                decimal sum = 0;

                foreach (OrderServicese os in App.context.OrderServicese)
                {
                    if (os.ServiceCode == service.Code && os.Status == "Completed")
                    {
                        Orderse order = FindOrder((int)os.OrderId);
                        if (order != null && order.CreationDate >= start && order.CreationDate <= end)
                        {
                            count++;
                            sum += (int)os.Cost;
                        }
                    }
                }

                if (count > 0)
                {
                    list.Add(new ServicesReportItem
                    {
                        ServiceName = service.Name,
                        Count = count,
                        Sum = sum,
                        Average = sum / count
                    });
                    totalCount += count;
                    totalSum += sum;
                }
            }

            list.Add(new ServicesReportItem
            {
                ServiceName = "ИТОГО:",
                Count = totalCount,
                Sum = totalSum,
                Average = 0
            });

            dgReport.ItemsSource = list;
        }

        private void GenerateQualityControlReport()
        {
            List<QualityReportItem> list = new List<QualityReportItem>();

            foreach (ResearchResults res in App.context.ResearchResults)
            {
                OrderServicese os = FindOrderService((int)res.OrderServiceId);
                if (os != null)
                {
                    Orderse order = FindOrder((int)os.OrderId);
                    if (order != null && order.CreationDate >= dpStart.SelectedDate && order.CreationDate <= dpEnd.SelectedDate)
                    {
                        Servicese service = FindService((int)os.ServiceCode);

                        list.Add(new QualityReportItem
                        {
                            Date = order.CreationDate.Value.ToString("dd.MM.yyyy"),
                            ServiceName = service?.Name ?? "Услуга",
                            Density = res.Density,
                            Mercury = res.MercuryConc,
                            Creosote = res.CreosoteConc,
                            Potassium = res.PotassiumConc,
                            HeavyMetals = res.HeavyMetalsConc
                        });
                    }
                }
            }

            if (list.Count > 0)
            {
                CalculateStatistics(list);
            }

            dgReport.ItemsSource = list;
        }

        private void GenerateWorkTimeReport()
        {
            List<WorkTimeItem> list = new List<WorkTimeItem>();
            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value.AddDays(1).AddSeconds(-1); // конец дня

            foreach (LoginHistory lh in App.context.LoginHistory)
            {
                if (lh.AttemptTime >= start && lh.AttemptTime <= end && lh.IsSuccess == true)
                {
                    Userse user = FindUserByLogin(lh.UserLogin);

                    list.Add(new WorkTimeItem
                    {
                        Date = lh.AttemptTime.Value.ToString("dd.MM.yyyy HH:mm"),
                        UserName = user?.FullName ?? lh.UserLogin,
                        Role = GetRoleName(user?.RoleType),
                        IP = lh.IP
                    });
                }
            }

            dgReport.ItemsSource = list;
        }

        private Orderse FindOrder(int id)
        {
            foreach (Orderse o in App.context.Orderse) if (o.Id == id) return o;
            return null;
        }

        private OrderServicese FindOrderService(int id)
        {
            foreach (OrderServicese os in App.context.OrderServicese) if (os.Id == id) return os;
            return null;
        }

        private Servicese FindService(int code)
        {
            foreach (Servicese s in App.context.Servicese) if (s.Code == code) return s;
            return null;
        }

        private Userse FindUserByLogin(string login)
        {
            foreach (Userse u in App.context.Userse) if (u.Login == login) return u;
            return null;
        }

        private string GetRoleName(int? role)
        {
            if (role == 0) return "Админ";
            if (role == 1) return "Лаборант";
            if (role == 2) return "Исследователь";
            if (role == 3) return "Бухгалтер";
            return "Неизвестно";
        }

        private void CalculateStatistics(List<QualityReportItem> list)
        {
            decimal sumDensity = 0;
            foreach (var item in list) sumDensity += item.Density ?? 0;
            decimal avgDensity = sumDensity / list.Count;

            decimal sumDiff = 0;
            foreach (var item in list)
            {
                decimal diff = (item.Density ?? 0) - avgDensity;
                sumDiff += diff * diff;
            }
            decimal stdDev = (decimal)Math.Sqrt((double)(sumDiff / list.Count));

            MessageBox.Show(string.Format(
                "Статистика контроля качества:\n" +
                "Количество исследований: {0}\n" +
                "Средняя плотность: {1:0.00}%\n" +
                "Ср.кв.отклонение: {2:0.00}%\n" +
                "Коэф. вариации: {3:0.00}%",
                list.Count, avgDensity, stdDev, (stdDev / avgDensity) * 100));
        }

        

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }

        private void cmbReportType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }

    public class ServicesReportItem
    {
        public string ServiceName { get; set; }
        public int Count { get; set; }
        public decimal Sum { get; set; }
        public decimal Average { get; set; }
    }

    public class QualityReportItem
    {
        public string Date { get; set; }
        public string ServiceName { get; set; }
        public decimal? Density { get; set; }
        public decimal? Mercury { get; set; }
        public decimal? Creosote { get; set; }
        public decimal? Potassium { get; set; }
        public decimal? HeavyMetals { get; set; }
    }

    public class WorkTimeItem
    {
        public string Date { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public string IP { get; set; }
    }
}
