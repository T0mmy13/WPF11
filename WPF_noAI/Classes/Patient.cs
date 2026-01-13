using Microsoft.EntityFrameworkCore.Infrastructure;
using System;

namespace WPF_noAI.Classes
{
    public class Patient : ObservableObject
    {
        private int _id;
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private DateTime _birthday = new DateTime(2001, 1, 1);
        private string _phoneNumber;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        public string Name
        {
            get => _firstName;
            set => SetProperty(ref _firstName, value);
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
        public DateTime Birthday
        {
            get => _birthday;
            set => SetProperty(ref _birthday, value);
        }
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetProperty(ref _phoneNumber, value);
        }
    }
}