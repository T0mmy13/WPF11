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
    public partial class PatientFormPage : Page
    {
        private PatientsService _service = new PatientsService();
        public Patient _patient = new Patient();
        bool isEdit = false;

        public PatientFormPage(Patient? _editPatient = null)
        {
            InitializeComponent();
            if (_editPatient != null)
            {
                _patient = _editPatient;
                isEdit = true;
            }
            DataContext = _patient;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(TBLName) ||
                Validation.GetHasError(TBName) ||
                Validation.GetHasError(TBMName) ||
                Validation.GetHasError(TBPhoneNumber) ||
                Validation.GetHasError(TBBirthday))
            {
                MessageBox.Show("Исправьте ошибки в форме перед сохранением", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if (isEdit)
                    _service.Commit();
                else
                    _service.Add(_patient);
                NavigationService.GoBack();
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}