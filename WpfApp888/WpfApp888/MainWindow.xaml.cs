using System.IO;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace WpfApp888
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow :Window
    {
        public Doctor CurrentDoctor { get; set; } = new Doctor( );
        public Pacient CurrentPacient { get; set; } = new Pacient( );
        public Pacient DraftPacient { get; set; } = new Pacient( );

        private readonly string doctorsPath = "Doctors";
        private readonly string patientsPath = "Patients";

        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
        public MainWindow ()
        {
            InitializeComponent( );
            Directory.CreateDirectory(doctorsPath);
            Directory.CreateDirectory(patientsPath);
            DataContext = this;
            UpdateStatistics( );
        }
        private int GenerateId (int digits)
        {
            Random rand = new Random( );
            int min = (int) Math.Pow(10, digits - 1);
            int max = (int) Math.Pow(10, digits) - 1;
            return rand.Next(min, max);
        }

        private void RegisterDoctor_Click (object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentDoctor.LastName) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Name) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Password) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Specialisation))
            {
                MessageBox.Show("Заполните все поля для регистрации!");
                return;
            }

            CurrentDoctor.Id = GenerateId(5);
            string filePath = Path.Combine(doctorsPath, $"D_{CurrentDoctor.Id}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(CurrentDoctor, jsonOptions));
            MessageBox.Show($"Доктор зарегистрирован! ID: {CurrentDoctor.Id}");

            UpdateStatistics( );
            CurrentDoctor = new Doctor( );
            DataContext = null;
            DataContext = this;
        }

        private void LoginDoctor_Click (object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(DoctorIdInput.Text, out int id))
            {
                MessageBox.Show("Введите корректный ID доктора!");
                return;
            }

            string filePath = Path.Combine(doctorsPath, $"D_{id}.json");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Доктор не найден!");
                return;
            }

            var loaded = JsonSerializer.Deserialize<Doctor>(File.ReadAllText(filePath), jsonOptions);
            if (loaded == null || loaded.Password != DoctorPasswordInput.Text)
            {
                MessageBox.Show("Неверный пароль!");
                return;
            }

            CurrentDoctor = loaded;
            DataContext = null;
            DataContext = this;
            MessageBox.Show($"Добро пожаловать, {CurrentDoctor.LastName} {CurrentDoctor.Name}!");
        }

        private void AddPatient_Click2 (object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentPacient.LastName) ||
                string.IsNullOrWhiteSpace(CurrentPacient.Name) ||
                string.IsNullOrWhiteSpace(CurrentPacient.Birthday))
            {
                MessageBox.Show("Введите ФИО и дату рождения!");
                return;
            }

            CurrentPacient.Id = GenerateId(7);
            string filePath = Path.Combine(patientsPath, $"P_{CurrentPacient.Id}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(CurrentPacient, jsonOptions));
            MessageBox.Show($"Пациент добавлен! ID: {CurrentPacient.Id}");
            CurrentPacient = new Pacient( );
            DataContext = null;
            DataContext = this;
            UpdateStatistics( );
        }

        private void AddPatient_Click (object sender, RoutedEventArgs e)
        {
            if (DraftPacient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            string fioDoctor = LastDoctorFioInput.Text.Trim( );
            if (string.IsNullOrWhiteSpace(fioDoctor))
            {
                MessageBox.Show("Введите ФИО последнего врача!");
                return;
            }

            Doctor? foundDoctor = null;
            foreach (var file in Directory.GetFiles(doctorsPath, "D_*.json"))
            {
                var doc = JsonSerializer.Deserialize<Doctor>(File.ReadAllText(file), jsonOptions);
                if (doc != null)
                {
                    string fullName = $"{doc.LastName} {doc.Name} {doc.MiddleName}".Trim( );
                    if (string.Equals(fullName, fioDoctor, StringComparison.OrdinalIgnoreCase))
                    {
                        foundDoctor = doc;
                        break;
                    }
                }
            }

            if (foundDoctor == null)
            {
                var res = MessageBox.Show("Такого врача нет. Добавить нового?", "Врач не найден",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

            }

            DraftPacient.LastDoctor = foundDoctor.Id;
            DraftPacient.LastAppointment = DraftPacient.LastAppointment?.Trim( ) ?? "";
            string filePath = Path.Combine(patientsPath, $"P_{DraftPacient.Id}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(DraftPacient, jsonOptions));

            MessageBox.Show("Информация о пациенте обновлена!");
            UpdateStatistics( );
        }

        private void SearchPatientForEdit_Click (object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PatientSearchInput.Text, out int id))
            {
                MessageBox.Show("введите корректный ID пациента!");
                return;
            }

            string filePath = Path.Combine(patientsPath, $"P_{id}.json");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("пациент не найден!");
                return;
            }

            DraftPacient = JsonSerializer.Deserialize<Pacient>(File.ReadAllText(filePath), jsonOptions) ?? new Pacient( );
            DataContext = null;
            DataContext = this;


            if (DraftPacient.LastDoctor != 0)
            {
                string doctorFile = Path.Combine(doctorsPath, $"D_{DraftPacient.LastDoctor}.json");
                if (File.Exists(doctorFile))
                {
                    var doc = JsonSerializer.Deserialize<Doctor>(File.ReadAllText(doctorFile), jsonOptions);
                    if (doc != null)
                        LastDoctorFioInput.Text = $"{doc.LastName} {doc.Name} {doc.MiddleName}";
                }
            }

            MessageBox.Show($"Пациент {DraftPacient.LastName} {DraftPacient.Name} найден!");
        }

        private void SearchPatient_Click (object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PatientEditIdInput.Text, out int id))
            {
                MessageBox.Show("Введите корректный ID пациента!");
                return;
            }

            string filePath = Path.Combine(patientsPath, $"P_{id}.json");
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Пациент не найден!");
                return;
            }

            CurrentPacient = JsonSerializer.Deserialize<Pacient>(File.ReadAllText(filePath), jsonOptions) ?? new Pacient( );
            DataContext = null;
            DataContext = this;
            MessageBox.Show("Пациент найден!");
        }

        private void ResetPatient_Click (object sender, RoutedEventArgs e)
        {
            if (DraftPacient.Id == 0)
            {
                MessageBox.Show("Пациент не выбран!");
                return;
            }

            string filePath = Path.Combine(patientsPath, $"P_{DraftPacient.Id}.json");
            if (File.Exists(filePath))
                File.Delete(filePath);

            DraftPacient = new Pacient( );
            DataContext = null;
            DataContext = this;
            MessageBox.Show("Пациент удалён!");
            UpdateStatistics( );
        }

        private void UpdateStatistics ()
        {
            int doctorCount = Directory.GetFiles(doctorsPath, "D_*.json").Length;
            int patientCount = Directory.GetFiles(patientsPath, "P_*.json").Length;
            int total = doctorCount + patientCount;
            DoctorCountText.Text = doctorCount.ToString( );
            PatientCountText.Text = patientCount.ToString( );
            TotalFilesText.Text = total.ToString( );
        }

    
}
}