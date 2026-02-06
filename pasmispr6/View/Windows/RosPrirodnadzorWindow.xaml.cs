using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Логика взаимодействия для RosPrirodnadzorWindow.xaml
    /// </summary>
    public partial class RosPrirodnadzorWindow : Window
    {
        public RosPrirodnadzorWindow()
        {
            InitializeComponent();

            if (App.currentUser != null)
            {
                txtNotifLabFIO.Text = App.currentUser.FullName;
            }
        }

       
        private void open_Click(object sender, RoutedEventArgs e)
        {
Process.Start("https://rpn.gov.ru/fkko/");
        }

        private void report_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = "Заявление_на_лицензию_" + DateTime.Now.ToString("ddMMyyyy") + ".txt";
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\" + fileName;

                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("ЗАЯВЛЕНИЕ НА ЛИЦЕНЗИРОВАНИЕ");
                    writer.WriteLine("=====================================");
                    writer.WriteLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy"));
                    writer.WriteLine("");
                    writer.WriteLine("Организация: " + txtLicCompany.Text);
                    writer.WriteLine("ИНН: " + txtLicINN.Text);
                    writer.WriteLine("Группа отходов: " + (cmbWasteGroup.SelectedItem as ComboBoxItem)?.Content);
                    writer.WriteLine("");
                    writer.WriteLine("Ответственное лицо: " + txtLicFIO.Text);
                    writer.WriteLine("");
                    writer.WriteLine("Прошу предоставить лицензию на деятельность по сбору, транспортированию, обработке, утилизации, обезвреживанию, размещению отходов I - IV классов опасности.");
                }

                MessageBox.Show("Заявление сохранено на рабочий стол: " + fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }

        private void pdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\Документы\\Уведомления в ФР";
                if (!Directory.Exists(docsPath))
                {
                    Directory.CreateDirectory(docsPath);
                }

                string activity = "";
                if (chkTransport.IsChecked == true) activity += "Транспортирование_";
                if (chkUtilization.IsChecked == true) activity += "Утилизация_";

                if (activity == "") activity = "Мероприятия_";

                string fileName = activity + DateTime.Now.ToString("dd_MM_yyyy") + ".txt";
                string fullPath = docsPath + "\\" + fileName;

                using (StreamWriter writer = new StreamWriter(fullPath))
                {
                    writer.WriteLine("УВЕДОМЛЕНИЕ О ПРОВЕДЕННЫХ МЕРОПРИЯТИЯХ");
                    writer.WriteLine("=====================================");
                    writer.WriteLine("Дата подачи: " + DateTime.Now.ToString("dd.MM.yyyy"));
                    writer.WriteLine("");
                    writer.WriteLine("1. Организация: " + txtNotifCompany.Text);
                    writer.WriteLine("   ИНН: " + txtNotifINN.Text);
                    writer.WriteLine("   Адрес: " + txtNotifAddress.Text);
                    writer.WriteLine("");
                    writer.WriteLine("2. Тип отходов: " + (cmbWasteType.SelectedItem as ComboBoxItem)?.Content);
                    writer.WriteLine("");
                    writer.WriteLine("3. Мероприятия:");
                    if (chkTransport.IsChecked == true) writer.WriteLine("   - Транспортирование");
                    if (chkUtilization.IsChecked == true) writer.WriteLine("   - Утилизация");
                    if (chkStorage.IsChecked == true) writer.WriteLine("   - Хранение");
                    if (chkBurial.IsChecked == true) writer.WriteLine("   - Захоронение");
                    writer.WriteLine("");
                    writer.WriteLine("4. Запрос на захоронение:");
                    writer.WriteLine("   Место: " + (cmbBurialPlace.SelectedItem as ComboBoxItem)?.Content);
                    writer.WriteLine("   Масса: " + txtMass.Text + " кг");
                    writer.WriteLine("   Дата: " + dpBurialDate.SelectedDate?.ToString("dd.MM.yyyy"));
                    writer.WriteLine("");
                    writer.WriteLine("5. Ответственное лицо:");
                    writer.WriteLine("   ФИО: " + txtNotifLabFIO.Text);
                    writer.WriteLine("   Телефон: " + txtNotifPhone.Text);
                }

                MessageBox.Show("Уведомление сохранено:\n" + fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnSaveNotification_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show("Уведомление сохранено в базе данных (заглушка)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }

        }
    }
}

