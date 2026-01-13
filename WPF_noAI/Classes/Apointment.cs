using System;

namespace WPF_noAI.Classes
{
    public class Apointment : ObservableObject
    {
        private int _id;
        private string _diagnos;
        private string _recomendation;
        private DateTime _dateApointment;
        private int _doctorId;
        private int _patientId;
        private Doctor _doctor;
        private Patient _patient;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        public string Diagnos
        {
            get => _diagnos;
            set => SetProperty(ref _diagnos, value);
        }
        public string Recomendation
        {
            get => _recomendation;
            set => SetProperty(ref _recomendation, value);
        }
        public DateTime DateApointment
        {
            get => _dateApointment;
            set => SetProperty(ref _dateApointment, value);
        }
        public int DoctorId
        {
            get => _doctorId;
            set => SetProperty(ref _doctorId, value);
        }
        public int PatientId
        {
            get => _patientId;
            set => SetProperty(ref _patientId, value);
        }
        public Doctor Doctor
        {
            get => _doctor;
            set => SetProperty(ref _doctor, value);
        }
        public Patient Patient
        {
            get => _patient;
            set => SetProperty(ref _patient, value);
        }
    }
}