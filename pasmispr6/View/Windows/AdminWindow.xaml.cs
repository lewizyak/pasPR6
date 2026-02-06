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

namespace pasmispr6.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private List<LoginHistory> allHistory = new List<LoginHistory>();
        private List<ActiveUser> activeUsers = new List<ActiveUser>();

        public class ActiveUser
        {
            public string FullName { get; set; }
            public string Role { get; set; }
            public string SessionTime { get; set; }
            public string IP { get; set; }
            public string StartTime { get; set; }
            public int UserId { get; set; } // для блокировки
        }
        public AdminWindow()
        {
            InitializeComponent();
            if (App.currentUser != null)
            {
                txtAdminName.Text = App.currentUser.FullName;
            }

            LoadHistory();
            LoadActiveUsers();
        }
        private void LoadHistory()
        {
            allHistory.Clear();
            foreach (LoginHistory record in App.context.LoginHistory)
            {
                allHistory.Add(record);
            }

            allHistory.Reverse();
            dgHistory.ItemsSource = allHistory;
        }

        private void LoadActiveUsers()
        {
            activeUsers.Clear();

            DateTime today = DateTime.Today;
            foreach (LoginHistory record in App.context.LoginHistory)
            {
                if (record.IsSuccess == true && record.AttemptTime >= today)
                {
                    Userse user = FindUserByLogin(record.UserLogin);
                    if (user != null)
                    {
                        ActiveUser au = new ActiveUser();
                        au.FullName = user.FullName;
                        au.Role = GetRoleName(user.RoleType);
                        au.IP = record.IP;
                        if (record.AttemptTime != null)
                        {
                            au.StartTime = record.AttemptTime.Value.ToString("HH:mm:ss");
                        }
                        else
                        {
                            au.StartTime = "неизвестно";
                        }
                        au.UserId = user.Id;

                        TimeSpan diff = DateTime.Now - record.AttemptTime.Value;
                        au.SessionTime = diff.Hours + " ч " + diff.Minutes + " мин";

                        activeUsers.Add(au);
                    }
                }
            }

            dgActiveUsers.ItemsSource = activeUsers;
        }

        private Userse FindUserByLogin(string login)
        {
            foreach (Userse user in App.context.Userse)
            {
                if (user.Login == login)
                {
                    return user;
                }
            }
            return null;
        }

        private string GetRoleName(int? roleType)
        {
            if (roleType == 0) return "Админ";
            if (roleType == 1) return "Лаборант";
            if (roleType == 2) return "Исследователь";
            if (roleType == 3) return "Бухгалтер";
            return "Неизвестно";
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.currentUser = null;
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchLogin = txtSearchLogin.Text.ToLower();

            if (string.IsNullOrEmpty(searchLogin))
            {
                dgHistory.ItemsSource = allHistory;
                return;
            }

            List<LoginHistory> filtered = new List<LoginHistory>();
            foreach (LoginHistory record in allHistory)
            {
                if (record.UserLogin != null &&
                    record.UserLogin.ToLower().Contains(searchLogin))
                {
                    filtered.Add(record);
                }
            }

            dgHistory.ItemsSource = filtered;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            txtSearchLogin.Clear();
            dgHistory.ItemsSource = allHistory;
        }

        private void BtnSortDate_Click(object sender, RoutedEventArgs e)
        {
            allHistory.Reverse();
            dgHistory.ItemsSource = null;
            dgHistory.ItemsSource = allHistory;
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            ReportsWindow reports = new ReportsWindow();
            reports.Show();
        }

       

        private void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            if (dgActiveUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для отключения!");
                return;
            }

            ActiveUser user = (ActiveUser)dgActiveUsers.SelectedItem;
            MessageBox.Show("Пользователь " + user.FullName + " будет отключен при следующем запросе к серверу.\n(В учебной версии просто показываем это сообщение)");

        }
        private Userse FindUserById(int id)
        {
            foreach (Userse user in App.context.Userse)
            {
                if (user.Id == id)
                {
                    return user;
                }
            }
            return null;
        }
        private void BtnBlock_Click(object sender, RoutedEventArgs e)
        {
            if (dgActiveUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для блокировки!");
                return;
            }

            ActiveUser au = (ActiveUser)dgActiveUsers.SelectedItem;

            Userse user = FindUserById(au.UserId);
            if (user != null)
            {
                user.IsBlocked = true;
                App.context.SaveChanges();
                MessageBox.Show("Пользователь " + user.FullName + " заблокирован!");
                LoadActiveUsers();
            }
        }

        private void BtnNotify_Click(object sender, RoutedEventArgs e)
        {
            if (dgActiveUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для отправки уведомления!");
                return;
            }

            MessageBox.Show("Уведомление отправлено пользователю!\n(В реальной системе здесь было бы всплывающее окно у пользователя)");
        }
    }
    }

