using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_noAI.Classes;
using Microsoft.EntityFrameworkCore;

namespace WPF_noAI.Service
{
    public class ApointmentsService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Apointment> Apointments { get; set; } = new();

        public ApointmentsService()
        {
            GetAll();
        }

        public void Add(Apointment apointment, int doctorId, int patientId)
        {
            var _apointment = new Apointment
            {
                Diagnos = apointment.Diagnos,
                Recomendation = apointment.Recomendation,
                DateApointment = apointment.DateApointment,
                DoctorId = doctorId,
                PatientId = patientId
            };
            _db.Add<Apointment>(_apointment);
            Commit();
            Apointments.Add(_apointment);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var apointments = _db.Apointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .ToList();
            Apointments.Clear();
            foreach (var apointment in apointments)
            {
                Apointments.Add(apointment);
            }
        }

        public void Remove(Apointment apointment)
        {
            _db.Remove<Apointment>(apointment);
            if (Commit() > 0)
                if (Apointments.Contains(apointment))
                    Apointments.Remove(apointment);
        }

        public List<Apointment> GetApointmentsByPatientId(int patientId)
        {
            return _db.Apointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .ToList();
        }
    }
}