using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_noAI.Classes;

namespace WPF_noAI.Service
{
    public class DoctorsService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<Doctor> Doctors { get; set; } = new();

        public DoctorsService()
        {
            GetAll();
        }

        public void Add(Doctor doctor)
        {
            var _doctor = new Doctor
            {
                Name = doctor.Name,
                LastName = doctor.LastName,
                MiddleName = doctor.MiddleName,
                Specialization = doctor.Specialization,
                Password = doctor.Password
            };
            _db.Add<Doctor>(_doctor);
            Commit();
            Doctors.Add(_doctor);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var doctors = _db.Doctors.ToList();
            Doctors.Clear();
            foreach (var doctor in doctors)
            {
                Doctors.Add(doctor);
            }
        }

        public void Remove(Doctor doctor)
        {
            _db.Remove<Doctor>(doctor);
            if (Commit() > 0)
                if (Doctors.Contains(doctor))
                    Doctors.Remove(doctor);
        }

        public Doctor? Login(int id, string password)
        {
            return _db.Doctors.FirstOrDefault(d => d.Id == id && d.Password == password);
        }
    }
}