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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_noAI.Classes;
using WPF_noAI.Service;

namespace WPF_noAI.Pages
{
    public partial class LoginPage : Page
    {
        private DoctorsService _service = new DoctorsService();
        public Doctor _doctor = new Doctor();

        public LoginPage()
        {
            InitializeComponent();
            DataContext = _doctor;
        }

        private void Btn_click_registr(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new RegistrPage());
        }

        private void Btn_click_sign(object sender, RoutedEventArgs e)
        {
            var password = PassBox.Password;
            var loggedInDoctor = _service.Login(_doctor.Id, password);

            if (loggedInDoctor != null)
            {
                this.NavigationService.Navigate(new MainMenu(loggedInDoctor));
            }
            else
            {
                MessageBox.Show("Неверный ID или пароль");
            }
        }
    }
}