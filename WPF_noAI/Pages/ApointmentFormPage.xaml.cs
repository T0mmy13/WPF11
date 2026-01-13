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
    public partial class ApointmentFormPage : Page
    {
        private ApointmentsService _service = new ApointmentsService();
        public Apointment _apointment = new Apointment();
        private Patient _patient;
        private Doctor _doctor;

        public ApointmentFormPage(Patient patient, Doctor doctor)
        {
            InitializeComponent();
            _patient = patient;
            _doctor = doctor;
            _apointment.DateApointment = DateTime.Now;
            DataContext = _apointment;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            _service.Add(_apointment, _doctor.Id, _patient.Id);
            MessageBox.Show($"Прием пациента {_patient.Name} {_patient.LastName} завершен");
            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}