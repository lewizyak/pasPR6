using pasmispr6.Model;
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
using System.Windows.Threading;

namespace pasmispr6.View.Windows

{
    /// <summary>
    /// Логика взаимодействия для ResearcherWindow.xaml
    /// </summary>
    public partial class ResearcherWindow : Window
    {
        private int currentUtilizerId = 0;
        private string currentUtilizerName = "";
        private DispatcherTimer sessionTimer;
        private int secondsLeft = 120;
        private DispatcherTimer updateTimer;

        // Флаг для предотвращения рекурсивных вызовов
        private bool isUpdating = false;

        public class ServiceView
        {
            public int OrderId { get; set; }
            public string CaseCode { get; set; }
            public string ServiceName { get; set; }
            public string ClientName { get; set; }
            public string Status { get; set; }
            public int ServiceCode { get; set; }
            public int OrderServiceId { get; set; }
        }

        public class ProcessingView
        {
            public int OrderId { get; set; }
            public string ServiceName { get; set; }
            public string UtilizerName { get; set; }
            public string Progress { get; set; }
            public int ProgressValue { get; set; }
            public string Status { get; set; }
            public bool CanApprove { get; set; }
            public int OrderServiceId { get; set; }
            // Флаг что нужно сгенерировать результаты
            public bool NeedsResults { get; set; }
        }

        public ResearcherWindow()
        {
            InitializeComponent();
            if (App.currentUser != null)
            {
                txtUserName.Text = App.currentUser.FullName;
            }

            LoadPendingServices();
            StartSessionTimer();
            StartUpdateTimer();
        }
        private void LoadPendingServices()
        {
            var list = App.context.OrderServicese
                .AsNoTracking()
                .Where(os => os.Status == "Pending")
                .ToList()
                .Select(os => new ServiceView
                {
                    OrderServiceId = os.Id,
                    OrderId = (int)os.OrderId,
                    CaseCode = App.context.Orderse.AsNoTracking()
                        .FirstOrDefault(o => o.Id == os.OrderId)?.CaseCode,
                    ClientName = GetClientName(os.OrderId),
                    ServiceName = GetServiceName(os.ServiceCode),
                    Status = "Ожидает",
                    ServiceCode = (int)os.ServiceCode
                })
                .ToList();

            dgPendingServices.ItemsSource = list;
        }

        private string GetClientName(int? orderId)
        {
            if (orderId == null) return "Неизвестно";
            var order = App.context.Orderse.AsNoTracking().FirstOrDefault(o => o.Id == orderId);
            if (order == null) return "Неизвестно";
            var client = App.context.Clientse.AsNoTracking().FirstOrDefault(c => c.Id == order.ClientId);
            return client?.FullName ?? "Неизвестно";
        }

        private string GetServiceName(int? serviceCode)
        {
            if (serviceCode == null) return "Услуга";
            var service = App.context.Servicese.AsNoTracking().FirstOrDefault(s => s.Code == serviceCode);
            return service?.Name ?? "Услуга " + serviceCode;
        }

        private void logout_Click(object sender, RoutedEventArgs e)
        {
            sessionTimer?.Stop();
            updateTimer?.Stop();

            App.currentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void reflesh_Click(object sender, RoutedEventArgs e)
        {
            LoadPendingServices();
            LoadProcessingServices();
        }

        private void btnBiorad_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            currentUtilizerId = Convert.ToInt32(btn.Tag);
            currentUtilizerName = btn.Content.ToString();
            txtUtilizerStatus.Text = "Выбран: " + currentUtilizerName;

            btnLedetect.Background = System.Windows.Media.Brushes.Gray;
            btnBiorad.Background = System.Windows.Media.Brushes.Gray;
            btn.Background = System.Windows.Media.Brushes.Green;
        }

        private void send_Click(object sender, RoutedEventArgs e)
        {

            if (currentUtilizerId == 0)
            {
                MessageBox.Show("Сначала выберите утилизатор (Ledetect или Biorad)!");
                return;
            }

            ServiceView sv = (ServiceView)dgPendingServices.SelectedItem;
            if (sv == null)
            {
                MessageBox.Show("Выберите услугу для отправки!");
                return;
            }

            var service = App.context.Servicese.AsNoTracking().FirstOrDefault(s => s.Code == sv.ServiceCode);
            if (service != null && service.AvailableUtilizers != null)
            {
                if (!service.AvailableUtilizers.Contains(currentUtilizerName))
                {
                    MessageBox.Show("Утилизатор " + currentUtilizerName + " не может выполнять эту услугу!");
                    return;
                }
            }

            var os = App.context.OrderServicese.Find(sv.OrderServiceId);
            if (os != null)
            {
                os.Status = "Processing";
                os.UtilizerId = currentUtilizerId;
                os.SentToUtilizerTime = DateTime.Now;
                App.context.SaveChanges();

                MessageBox.Show("Услуга отправлена на утилизатор " + currentUtilizerName + "!\nПроцесс займет 10-30 секунд.");

                LoadPendingServices();
                LoadProcessingServices();
            }
        }
        private void StartUpdateTimer()
        {
            updateTimer = new DispatcherTimer();
            updateTimer.Interval = TimeSpan.FromSeconds(2);
            updateTimer.Tick += (s, e) => LoadProcessingServices();
            updateTimer.Start();
        }

        private void LoadProcessingServices()
        {
            if (isUpdating) return;
            isUpdating = true;

            try
            {
                var processingIds = new List<int>();

                var list = App.context.OrderServicese
                    .AsNoTracking()
                    .Where(os => os.Status == "Processing")
                    .ToList()
                    .Select(os =>
                    {
                        TimeSpan diff = DateTime.Now - (os.SentToUtilizerTime ?? DateTime.Now);
                        int seconds = (int)diff.TotalSeconds;
                        int progress = Math.Min(seconds * 10, 100);

                        var pv = new ProcessingView
                        {
                            OrderServiceId = os.Id,
                            OrderId = (int)os.OrderId,
                            ServiceName = GetServiceName(os.ServiceCode),
                            UtilizerName = GetUtilizerName(os.UtilizerId),
                            ProgressValue = progress,
                            Progress = progress + "%",
                            Status = progress < 100 ? "В работе" : "Готово",
                            CanApprove = progress >= 100,
                            NeedsResults = progress >= 100 && !HasResults(os.Id)
                        };

                        if (pv.NeedsResults)
                        {
                            processingIds.Add(os.Id);
                        }

                        return pv;
                    })
                    .ToList();

                dgProcessingServices.ItemsSource = list;

                foreach (var id in processingIds)
                {
                    GenerateResearchResults(id);
                }
            }
            finally
            {
                isUpdating = false;
            }
        }

        private string GetUtilizerName(int? utilizerId)
        {
            if (utilizerId == null) return "Неизвестно";
            var util = App.context.Utilizerse.AsNoTracking().FirstOrDefault(u => u.Id == utilizerId);
            return util?.Name ?? "Неизвестно";
        }

        private bool HasResults(int orderServiceId)
        {
            return App.context.ResearchResults.AsNoTracking()
                .Any(r => r.OrderServiceId == orderServiceId);
        }

        private void GenerateResearchResults(int orderServiceId)
        {
            try
            {
                if (HasResults(orderServiceId)) return;

                Random r = new Random();
                var res = new ResearchResults
                {
                    OrderServiceId = orderServiceId,
                    Density = r.Next(10, 95),
                    Dispersity = r.Next(5, 80),
                    MercuryConc = r.Next(0, 10),
                    CreosoteConc = r.Next(0, 15),
                    PotassiumConc = r.Next(0, 20),
                    HeavyMetalsConc = r.Next(0, 25),
                    ResearchDate = DateTime.Now,
                    LabResearcherId = App.currentUser.Id
                };

                App.context.ResearchResults.Add(res);
                App.context.SaveChanges();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GenerateResearchResults error: " + ex.Message);
            }
        }

        private void aprovebtn_Click(object sender, RoutedEventArgs e)
        {
            updateTimer?.Stop();

            try
            {
                var button = sender as Button;

                var processingView = button?.DataContext as ProcessingView;

                if (processingView == null)
                {
                    MessageBox.Show("Ошибка: не удалось определить услугу для одобрения.");
                    return;
                }

                var orderService = App.context.OrderServicese
                    .FirstOrDefault(os => os.Id == processingView.OrderServiceId);

                if (orderService == null)
                {
                    MessageBox.Show("Ошибка: услуга не найдена в базе данных.");
                    return;
                }

                TimeSpan diff = DateTime.Now - (orderService.SentToUtilizerTime ?? DateTime.Now);

                if (diff.TotalSeconds < 10)
                {
                    MessageBox.Show("Утилизация ещё не завершена. Подождите.");
                    return;
                }

                orderService.Status = "Completed";
                orderService.IsApproved = true;
                orderService.CompletedTime = DateTime.Now;

                App.context.SaveChanges();

                MessageBox.Show("Результат одобрен! Услуга выполнена.");
                LoadProcessingServices();
            }
            finally
            {
                updateTimer?.Start();
            }
        }
        private void StartSessionTimer()
        {
            sessionTimer = new DispatcherTimer();
            sessionTimer.Interval = TimeSpan.FromSeconds(1);

            sessionTimer.Tick += (s, e) =>
            {
                secondsLeft--;
                int minutes = secondsLeft / 60;
                int seconds = secondsLeft % 60;
                txtTimer.Text = minutes.ToString("00") + ":" + seconds.ToString("00");

                if (secondsLeft == 60)
                {
                    MessageBox.Show("Осталась 1 минута до кварцевания!");
                    txtTimer.Foreground = System.Windows.Media.Brushes.Orange;
                }

                if (secondsLeft <= 0)
                {
                    sessionTimer.Stop();
                    MessageBox.Show("Сеанс завершен!");
                    logout_Click(null, null);
                }
            };

            sessionTimer.Start();
        }

        private void btnLedetect_Click(object sender, RoutedEventArgs e)
        {

        }
    }


}

