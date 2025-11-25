using pract7_trpo.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pract7_trpo.Pages
{
    public partial class LoginPage : Page
    {
        private Doctor currentDoctor = new Doctor();
        Random rng = new Random();
        Info info;
        public LoginPage(Info _info)
        {
            InitializeComponent();
            info = _info;
            LoginForm.DataContext = currentDoctor;
        }
        private string CreateID()
        {
            if (!File.Exists("IDS.txt"))
            {
                StreamWriter sw1 = new StreamWriter("IDS.txt");
                sw1.Close();
            }
            string[] takenIDS = File.ReadAllLines("IDS.txt");
            int newID;
            bool taken = false;
            do
            {
                newID = rng.Next(10000, 100000);
                foreach (string id in takenIDS)
                {
                    if (Convert.ToInt32(id) == newID)
                    {
                        taken = true;
                    }
                }

            } while (taken == true);

            StreamWriter sw = File.AppendText("IDS.txt");
            sw.WriteLine(newID);
            sw.Close();

            return newID.ToString();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (currentDoctor.ID != string.Empty)
            {
                if (File.Exists($"D_{currentDoctor.ID}"))
                {
                    string jsonString = File.ReadAllText($"D_{currentDoctor.ID}");
                    Doctor tempDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);
                    if (currentDoctor.Password == tempDoctor.Password)
                    {
                        currentDoctor = tempDoctor;
                        NavigationService.Navigate(new MainForm(currentDoctor, info));
                    }
                    else
                    {
                        currentDoctor = new Doctor();
                        LoginForm.DataContext = currentDoctor;
                        MessageBox.Show("Неверный пароль");
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь не найден");
                }
            }
            else
            {
                MessageBox.Show("Все поля должны быть заполнены");
            }
        }
        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage(info));
        }
    }
}
