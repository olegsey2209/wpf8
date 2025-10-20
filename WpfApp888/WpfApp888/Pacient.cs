using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp888
{
    public class Pacient :INotifyPropertyChanged
    {
        private int _id = 0;
        private string _name = "";
        private string _lastName = "";
        private string _middleName = "";
        private string _birthday ="";
        private string _lastAppointment = "";
        private int _lastDoctor = 0;
        private string _diagnosis = "";
        private string _recomendations = "";

        public int Id
        {
            get => _id;
            set { if (_id != value) { _id = value; OnPropertyChanged( ); } }
        }

        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged( ); } }
        }

        public string LastName
        {
            get => _lastName;
            set { if (_lastName != value) { _lastName = value; OnPropertyChanged( ); } }
        }

        public string MiddleName
        {
            get => _middleName;
            set { if (_middleName != value) { _middleName = value; OnPropertyChanged( ); } }
        }

        public string Birthday
        {
            get => _birthday;
            set { if (_birthday != value) { _birthday = value; OnPropertyChanged( ); } }
        }

        public string LastAppointment
        {
            get => _lastAppointment;
            set { if (_lastAppointment != value) { _lastAppointment = value; OnPropertyChanged( ); } }
        }

        public int LastDoctor
        {
            get => _lastDoctor;
            set { if (_lastDoctor != value) { _lastDoctor = value; OnPropertyChanged( ); } }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { if (_diagnosis != value) { _diagnosis = value; OnPropertyChanged( ); } }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { if (_recomendations != value) { _recomendations = value; OnPropertyChanged( ); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged ([CallerMemberName] string? prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
