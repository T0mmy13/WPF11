using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_noAI.Classes;

namespace WPF_noAI.Service
{
    public class PatientsService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Patient> Patients { get; set; } = new();

        public PatientsService()
        {
            GetAll();
        }

        public void Add(Patient patient)
        {
            var _patient = new Patient
            {
                Name = patient.Name,
                LastName = patient.LastName,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                PhoneNumber = patient.PhoneNumber
            };
            _db.Add<Patient>(_patient);
            Commit();
            Patients.Add(_patient);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var patients = _db.Patients.ToList();
            Patients.Clear();
            foreach (var patient in patients)
            {
                Patients.Add(patient);
            }
        }

        public void Remove(Patient patient)
        {
            // Сначала удаляем все приемы этого пациента
            var patientApointments = _db.Apointments.Where(a => a.PatientId == patient.Id).ToList();
            _db.Apointments.RemoveRange(patientApointments);

            // Затем удаляем пациента
            _db.Remove<Patient>(patient);

            if (Commit() > 0)
                if (Patients.Contains(patient))
                    Patients.Remove(patient);
        }
    }
}