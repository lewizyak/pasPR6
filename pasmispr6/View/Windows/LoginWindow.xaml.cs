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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private int errorCount = 0;
        private bool isBlocked = false;
        private DispatcherTimer blockTimer;
        private int secondsLeft = 10;
        public LoginWindow()
        {
            InitializeComponent();
        }

       

        private void SaveHistory(string login, bool success, string errorText)
        {
            try
            {
                LoginHistory history = new LoginHistory();
                history.UserLogin = login;
                history.UserType = "Employee";
                history.AttemptTime = DateTime.Now;
                history.IP = "127.0.0.1";
                history.IsSuccess = success;
                history.ErrorMessage = errorText;

                App.context.LoginHistory.Add(history);
                App.context.SaveChanges();
            }
            catch
            {
            }
        }

        private void StartBlock()
        {
            isBlocked = true;
            LoginBtn.IsEnabled = false;
            secondsLeft = 10;
            txtBlockTimer.Visibility = Visibility.Visible;

            MessageBox.Show("Слишком много ошибок! Блокировка на 10 секунд.");

            blockTimer = new DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);

            blockTimer.Tick += BlockTimerTick;
            blockTimer.Start();
        }

        private void BlockTimerTick(object sender, EventArgs e)
        {
            secondsLeft = secondsLeft - 1;
            txtBlockTimer.Text = "Блокировка: " + secondsLeft + " сек";

            if (secondsLeft <= 0)
            {
                blockTimer.Stop();
                isBlocked = false;
                LoginBtn.IsEnabled = true;
                errorCount = 0;
                txtBlockTimer.Visibility = Visibility.Collapsed;
                MessageBox.Show("Блокировка снята! Можете войти.");
            }
        }
        private void OpenMainWindow(int role)
        {
            Window window = null;

            switch (role)
            {
                case 0: window = new AdminWindow(); break;
                case 1: window = new LabAssistantWindow(); break;
                case 2: window = new ResearcherWindow(); break;
                case 3: window = new AccountantWindow(); break;
                default:
                    MessageBox.Show("Неизвестная роль пользователя!");
                    return;
            }

            window?.Show();
        }
        private void StartSession()
        {
            DispatcherTimer sessionTimer = new DispatcherTimer();
            sessionTimer.Interval = TimeSpan.FromSeconds(1);

            DateTime startTime = DateTime.Now;
            bool warningShown = false;

            sessionTimer.Tick += (s, e) =>
            {
                TimeSpan passed = DateTime.Now - startTime;
                int secondsPassed = (int)passed.TotalSeconds;

                if (secondsPassed >= 60 && warningShown == false)
                {
                    warningShown = true;
                    MessageBox.Show("Внимание! Осталась 1 минута до конца сеанса.\nНужно провести кварцевание!");
                }

                if (secondsPassed >= 120)
                {
                    sessionTimer.Stop();
                    MessageBox.Show("Время сеанса истекло! Блокировка на 1 минуту.");

                    App.currentUser = null;

                    LoginWindow newLogin = new LoginWindow();
                    newLogin.Show();

                    foreach (Window window in Application.Current.Windows)
                    {
                        if (window != newLogin)
                        {
                            window.Close();
                        }
                    }
                }
            };

            sessionTimer.Start();
        }

      

        private void LoginBtn_Click_1(object sender, RoutedEventArgs e)
        {
            if (isBlocked)
            {
                MessageBox.Show("Вы заблокированы! Подождите " + secondsLeft + " секунд.");
                return;
            }

            try
            {
                string login = LoginTb.Text;
                string password = PasswordPb.Password;


                Userse foundUser = App.context.Userse.FirstOrDefault(u => u.Login == login && u.Password == password);

                if (foundUser != null)
                {
                    errorCount = 0;
                    SaveHistory(login, true, "");
                    foundUser.LastEnterDate = DateTime.Now;
                    foundUser.IP = "127.0.0.1";
                    App.context.SaveChanges();
                    App.currentUser = foundUser;
                    StartSession();
                    OpenMainWindow((int)foundUser.RoleType);
                    this.Close();
                }
                else
                {
                    errorCount++;
                    SaveHistory(login, false, "Неверный логин или пароль");
                    MessageBox.Show("Неверный логин или пароль!");

                    if (errorCount >= 2)
                    {
                        StartBlock();
                    }
                }
            }
            catch (System.Data.EntityException ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных!\nПроверьте, запущен ли SQL Server.\n" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
