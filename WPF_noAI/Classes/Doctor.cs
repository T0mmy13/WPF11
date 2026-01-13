using System;

namespace WPF_noAI.Classes
{
    public class Doctor : ObservableObject
    {
        private int _id;
        private string _name;
        private string _lastName;
        private string _middleName;
        private string _specialization;
        private string _password;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        public string LastName
        {
            get => _lastName;
            set => SetProperty(ref _lastName, value);
        }
        public string MiddleName
        {
            get => _middleName;
            set => SetProperty(ref _middleName, value);
        }
        public string Specialization
        {
            get => _specialization;
            set => SetProperty(ref _specialization, value);
        }
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }
    }
}