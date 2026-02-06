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
    /// Логика взаимодействия для Window4.xaml
    /// </summary>
    public partial class EditClientWindow : Window
    {
        private Clientse client;
        public bool Saved = false;
        public EditClientWindow(Clientse c)
        {
            InitializeComponent();
            client = c;

            txtFullName.Text = client.FullName;
            dpBirthDate.SelectedDate = client.BirthDate;
            txtPassport.Text = client.PassportData;
            txtPhone.Text = client.Phone;
            txtEmail.Text = client.Email;

            if (client.CompanyId != null)
            {
                chkCompany.IsChecked = true;
            }
        }

        

        private void Buttonsave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFullName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!");
                return;
            }
            client.FullName = txtFullName.Text;
            client.BirthDate = dpBirthDate.SelectedDate;
            client.PassportData = txtPassport.Text;

            App.context.SaveChanges();
            Saved = true;
            this.Close();
        }
    }
}
