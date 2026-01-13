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
    public partial class MainMenu : Page
    {
        public PatientsService service { get; set; } = new PatientsService();
        public Patient? patient { get; set; } = null;
        public Doctor currentDoctor { get; set; }

        public MainMenu(Doctor doctor)
        {
            InitializeComponent();
            currentDoctor = doctor;
            DataContext = this;
        }

        public void AddNewPatient(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PatientFormPage());
        }

        public void edit(object sender, EventArgs e)
        {
            if (patient == null)
            {
                MessageBox.Show("Выберите пациента из списка!");
                return;
            }
            NavigationService.Navigate(new PatientFormPage(patient));
        }

        public void DelPatient(object sender, RoutedEventArgs e)
        {
            if (patient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить пациента?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(patient);
            }
        }

        public void StartPriem(object sender, RoutedEventArgs e)
        {
            if (patient == null)
            {
                MessageBox.Show("Выберите пациента для начала приема!");
                return;
            }
            NavigationService.Navigate(new ApointmentFormPage(patient, currentDoctor));
        }

        public void ShowApointmentHistory(object sender, RoutedEventArgs e)
        {
            if (patient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }
            NavigationService.Navigate(new ApointmentHistoryPage(patient));
        }
    }
}