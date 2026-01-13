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
    public partial class RegistrPage : Page
    {
        private DoctorsService _service = new DoctorsService();
        public Doctor _doctor = new Doctor();

        public RegistrPage()
        {
            InitializeComponent();
            DataContext = _doctor;
        }

        private void Btn_click_GoBack(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }

        private void Btn_click_registr(object sender, RoutedEventArgs e)
        {
            _service.Add(_doctor);
            MessageBox.Show($"Вы зарегистрированы, ваш id: {_doctor.Id}");
            this.NavigationService.GoBack();
        }
    }
}