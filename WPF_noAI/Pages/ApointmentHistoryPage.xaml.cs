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
    public partial class ApointmentHistoryPage : Page
    {
        private ApointmentsService _service = new ApointmentsService();
        public Patient _patient;

        public ApointmentHistoryPage(Patient patient)
        {
            InitializeComponent();
            _patient = patient;
            DataContext = this;
            LoadApointmentHistory();
        }

        private void LoadApointmentHistory()
        {
            var history = _service.GetApointmentsByPatientId(_patient.Id);
            ApointmentsListBox.ItemsSource = history;
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}