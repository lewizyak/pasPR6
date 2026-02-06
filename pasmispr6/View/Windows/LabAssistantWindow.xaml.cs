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
    /// Логика взаимодействия для Window5.xaml
    /// </summary>
    public partial class LabAssistantWindow : Window
    {
        private Servicese selectedService = null;
        private Clientse currentClient = null;
        private DispatcherTimer sessionTimer;
        private int secondsLeft = 120;
        public LabAssistantWindow()
        {
            InitializeComponent();
            if (App.currentUser != null)
            {
                txtUserName.Text = App.currentUser.FullName;
            }
            txtCaseHint.Text = "Подсказка: " + GetNextCaseCode();
            LoadServices();
            StartSessionTimer();
        }
        private int GetNextCaseCode()
        {
            int maxCode = 0;
            foreach (Orderse order in App.context.Orderse)
            {
                int code = 0;
                if (int.TryParse(order.CaseCode, out code))
                {
                    if (code > maxCode)
                    {
                        maxCode = code;
                    }
                }
            }
            return maxCode + 1;
        }

        private void LoadServices()
        {
            List<Servicese> servicesList = new List<Servicese>();
            foreach (Servicese service in App.context.Servicese)
            {
                if (service.IsDeleted == false)
                {
                    servicesList.Add(service);
                }
            }
            dgServices.ItemsSource = servicesList;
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
                    MessageBox.Show("Внимание! Осталась 1 минута до конца сеанса!",
                                  "Предупреждение");
                    txtTimer.Foreground = System.Windows.Media.Brushes.Orange;
                }

                if (secondsLeft <= 0)
                {
                    sessionTimer.Stop();
                    MessageBox.Show("Сеанс завершён! Необходимо провести кварцевание.");

                    App.currentUser = null;
                    LoginWindow login = new LoginWindow();
                    login.Show();
                    Close();
                }
            };

            sessionTimer.Start();
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCaseCode.Text))
            {
                MessageBox.Show("Введите код кейса!");
                return;
            }

            if (currentClient == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            if (dgServices.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу!");
                return;
            }

            selectedService = dgServices.SelectedItem as Servicese;

            try
            {
                Orderse newOrder = new Orderse();
                newOrder.ClientId = currentClient.Id;
                newOrder.CaseCode = txtCaseCode.Text;
                newOrder.CreationDate = DateTime.Now;
                newOrder.Status = "Created";
                newOrder.CreatedByUserId = App.currentUser.Id;

                App.context.Orderse.Add(newOrder);
                App.context.SaveChanges();

                OrderServicese os = new OrderServicese();
                os.OrderId = newOrder.Id;
                os.ServiceCode = selectedService.Code;
                os.Status = "Pending";
                os.Cost = selectedService.Price;

                App.context.OrderServicese.Add(os);
                App.context.SaveChanges();

                MessageBox.Show("Заказ успешно создан! Номер: " + newOrder.Id);
                ClearForm();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errors = string.Join("\n", ex.EntityValidationErrors
                    .SelectMany(eve => eve.ValidationErrors)
                    .Select(ve => $"{ve.PropertyName}: {ve.ErrorMessage}"));
                MessageBox.Show("Ошибка валидации:\n" + errors);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                MessageBox.Show("Ошибка сохранения: " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
        private void ClearForm()
        {
            txtCaseCode.Clear();
            txtClientSearch.Clear();
            currentClient = null;
            selectedService = null;
            txtTotal.Text = "0.00 руб.";
            txtCaseHint.Text = "Подсказка: " + GetNextCaseCode();
            dgServices.SelectedItem = null;
        }
        private void BtnAddClient_Click(object sender, RoutedEventArgs e)
        {
            AddClientWindow addWindow = new AddClientWindow();
            addWindow.ShowDialog();
            if (addWindow.NewClient != null)
            {
                currentClient = addWindow.NewClient;
                txtClientSearch.Text = currentClient.FullName;
            }
        }

        private void btnEditClient_Click(object sender, RoutedEventArgs e)
        {
            if (currentClient == null)
            {
                MessageBox.Show("Сначала выберите клиента из списка!");
                return;
            }
            EditClientWindow editWin = new EditClientWindow(currentClient);
            editWin.ShowDialog();
            if (editWin.Saved)
            {
                txtClientSearch.Text = currentClient.FullName;
                MessageBox.Show("Данные клиента сохранены!");
            }
        }

        private void btnLogout_Click_1(object sender, RoutedEventArgs e)
        {
            if (sessionTimer != null)
            {
                sessionTimer.Stop();
            }

            App.currentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void dgServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgServices.SelectedItem is Servicese service)
            {
                selectedService = service;
                txtCaseCode.Text = service.Code.ToString();
                txtTotal.Text = service.Price.ToString("0.00") + " руб.";
            }
        }

      

        private void listClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listClients.SelectedItem != null)
            {
                currentClient = (Clientse)listClients.SelectedItem;
                txtClientSearch.Text = currentClient.FullName;
                listClients.Visibility = Visibility.Collapsed;
                btnEditClient.IsEnabled = true;
            }
        }

        private void txtClientSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = txtServiceSearch.Text;

            if (searchText.Length < 1)
            {
                LoadServices();
                return;
            }
            List<Servicese> filtered = new List<Servicese>();
            foreach (Servicese service in App.context.Servicese)
            {
                if (service.Name != null)
                {
                    if (service.Name.ToLower().Contains(searchText.ToLower()))
                    {
                        filtered.Add(service);
                    }
                }
            }
            dgServices.ItemsSource = filtered;
        }

        private void listSelectedServices_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void txtServiceSearch_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
