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
    /// Логика взаимодействия для AddClientWindow.xaml
    /// </summary>
    public partial class AddClientWindow : Window
    {
        public Clientse NewClient { get; set; }
        public AddClientWindow()
        {
            InitializeComponent();
        }

       

        

        private void savebtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text) ||
                string.IsNullOrEmpty(txtPhone.Text) ||
                string.IsNullOrEmpty(txtEmail.Text) ||
                string.IsNullOrEmpty(txtLogin.Text) ||
                string.IsNullOrEmpty(txtPassword.Password))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            try
            {
                int? companyId = null;
                if (chkCompany.IsChecked == true && !string.IsNullOrEmpty(txtCompanyName.Text))
                {
                    Companies comp = new Companies();
                    comp.Name = txtCompanyName.Text;
                    comp.IsDeleted = false;

                    App.context.Companies.Add(comp);
                    App.context.SaveChanges();
                    companyId = comp.Id;
                }

                Clientse client = new Clientse();
                client.FullName = txtFullName.Text;
                client.BirthDate = dpBirthDate.SelectedDate;
                client.PassportData = txtPassport.Text;
                client.Phone = txtPhone.Text;
                client.Email = txtEmail.Text;
                client.Login = txtLogin.Text;
                client.Password = txtPassword.Password;
                client.CompanyId = companyId;
                client.IsDeleted = false;

                App.context.Clientse.Add(client);
                App.context.SaveChanges();

                NewClient = client;
                MessageBox.Show("Клиент добавлен!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void chkCompany_Unchecked_1(object sender, RoutedEventArgs e)
        {
            panelCompany.Visibility = Visibility.Collapsed;
        }

        private void chkCompany_Checked(object sender, RoutedEventArgs e)
        {
            panelCompany.Visibility = Visibility.Visible;
        }
    }
}