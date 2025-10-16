using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Bolnica_VAI
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public MainWindow()
        {
            InitializeComponent();

            CurrentDoctor = new Doctor();
            SelectedPacient = new Pacient();
            DataContext = this;

            ChangePacientDatePicker.SelectedDate = DateTime.Now;
            SelectedPacient.LastAppointment = DateTime.Now;

            UpdateSystemInfo();

            SearchTextBox.KeyDown += SearchTextBox_KeyDown;
            SearchBtn.Click += SearchBtn_Click;
            RegSumbitBtn.Click += RegSumbitBtn_Click;
            SumbitAutoBtn.Click += SumbitAutoBtn_Click;
            AddPatientBtn.Click += AddPatientBtn_Click;
            ChangeInformationBtn.Click += ChangeInformationBtn_Click;
            AddInformationBtn.Click += AddInformationBtn_Click;
        }

        private Doctor _currentDoctor;
        public Doctor CurrentDoctor
        {
            get => _currentDoctor;
            set
            {
                _currentDoctor = value;
                OnPropertyChanged();
            }
        }

        private Pacient selectedPacient;
        public Pacient SelectedPacient
        {
            get => selectedPacient;
            set
            {
                selectedPacient = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void UpdateSystemInfo()
        {
            int userCount = Directory.GetFiles(".", "D_*.json").Length;
            int pacientCount = Directory.GetFiles(".", "P_*.json").Length;
            SystemInfoText.Text = $"Врачи: {userCount} | Пациенты: {pacientCount}";
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) SearchPacient();
        }

        private void SearchBtn_Click(object sender, RoutedEventArgs e) => SearchPacient();

        private void SearchPacient()
        {
            if (CurrentDoctor.Id == 0)
            {
                MessageBox.Show("Сначала выполните авторизацию в системе");
                return;
            }

            if (string.IsNullOrEmpty(SearchTextBox.Text) || !int.TryParse(SearchTextBox.Text, out int pacientId))
            {
                MessageBox.Show("Введите корректный идентификатор пациента");
                return;
            }

            string pacientFile = $"P_{pacientId}.json";
            if (!File.Exists(pacientFile))
            {
                MessageBox.Show("Пациент с указанным ID не найден");
                ClearPacientInfo();
                return;
            }

            string json = File.ReadAllText(pacientFile);
            var pacient = JsonSerializer.Deserialize<Pacient>(json);

            SelectedPacient.Id = pacient.Id;
            SelectedPacient.Name = pacient.Name;
            SelectedPacient.LastName = pacient.LastName;
            SelectedPacient.MiddleName = pacient.MiddleName;
            SelectedPacient.Birthday = pacient.Birthday;
            SelectedPacient.LastAppointment = DateTime.Now;
            SelectedPacient.LastDoctor = CurrentDoctor.Id;
            SelectedPacient.Diagnosis = pacient.Diagnosis;
            SelectedPacient.Recommendations = pacient.Recommendations;

            ChangePacientDatePicker.SelectedDate = DateTime.Now;

            StatusText.Text = $"Найден пациент: {pacient.LastName} {pacient.Name} {pacient.MiddleName}";
        }

        private void ClearPacientInfo()
        {
            SelectedPacient.Id = 0;
            SelectedPacient.Name = "";
            SelectedPacient.LastName = "";
            SelectedPacient.MiddleName = "";
            SelectedPacient.Birthday = "";
            SelectedPacient.LastAppointment = DateTime.Now;
            SelectedPacient.LastDoctor = 0;
            SelectedPacient.Diagnosis = "";
            SelectedPacient.Recommendations = "";
        }

        private void RegSumbitBtn_Click(object sender, RoutedEventArgs e)
        {
            if (RegisterPasswordTextBox.Password != RegisterSumbitPassTextBox.Password)
            {
                MessageBox.Show("Введенные пароли не совпадают");
                return;
            }

            if (string.IsNullOrWhiteSpace(RegisterNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(RegisterSurNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(RegisterMidNameTextBox.Text) ||
                RegisterSpecComboBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля");
                return;
            }

            string specialisation = (RegisterSpecComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            Random random = new Random();
            int newId;
            bool idExists;

            do
            {
                newId = random.Next(10000, 100000);
                idExists = File.Exists($"D_{newId}.json");
            } while (idExists);

            var doctor = new Doctor
            {
                Id = newId,
                Name = RegisterNameTextBox.Text.Trim(),
                LastName = RegisterSurNameTextBox.Text.Trim(),
                MiddleName = RegisterMidNameTextBox.Text.Trim(),
                Specialisation = specialisation,
                Password = RegisterPasswordTextBox.Password
            };

            string fileName = $"D_{doctor.Id}.json";
            string json = JsonSerializer.Serialize(doctor, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fileName, json);

            CurrentDoctor = doctor;

            UpdateSystemInfo();
            StatusText.Text = $"Выполнен вход: {doctor.LastName} {doctor.Name} {doctor.MiddleName}";

            MessageBox.Show($"Регистрация завершена успешно.\nВаш идентификатор: {doctor.Id}");

            RegisterNameTextBox.Text = "";
            RegisterSurNameTextBox.Text = "";
            RegisterMidNameTextBox.Text = "";
            RegisterSpecComboBox.SelectedIndex = -1;
            RegisterPasswordTextBox.Password = "";
            RegisterSumbitPassTextBox.Password = "";
        }

        private void SumbitAutoBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(IDTextBox.Text) || !int.TryParse(IDTextBox.Text, out int userId))
            {
                MessageBox.Show("Введите корректный идентификатор врача");
                return;
            }

            string fileName = $"D_{userId}.json";
            if (!File.Exists(fileName))
            {
                MessageBox.Show("Врач с указанным ID не найден");
                return;
            }

            string json = File.ReadAllText(fileName);
            var user = JsonSerializer.Deserialize<Doctor>(json);

            if (user.Password != PassBox.Password)
            {
                MessageBox.Show("Неверный пароль");
                return;
            }

            CurrentDoctor = user;

            if (SelectedPacient != null && SelectedPacient.Id != 0)
            {
                SelectedPacient.LastDoctor = CurrentDoctor.Id;
            }

            StatusText.Text = $"Выполнен вход: {CurrentDoctor.LastName} {CurrentDoctor.Name} {CurrentDoctor.MiddleName}";
            IDTextBox.Text = "";
            PassBox.Password = "";
        }

        private void AddPatientBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentDoctor.Id == 0)
            {
                MessageBox.Show("Требуется авторизация врача");
                return;
            }

            if (string.IsNullOrEmpty(SelectedPacient.Name) ||
                string.IsNullOrEmpty(SelectedPacient.LastName) ||
                string.IsNullOrEmpty(SelectedPacient.MiddleName) ||
                string.IsNullOrEmpty(SelectedPacient.Birthday))
            {
                MessageBox.Show("Заполните все поля пациента");
                return;
            }

            SelectedPacient.LastDoctor = CurrentDoctor.Id;
            SelectedPacient.LastAppointment = DateTime.Now;

            Random random = new Random();
            int pacientId;
            bool idExists;

            do
            {
                pacientId = random.Next(1000000, 10000000);
                idExists = File.Exists($"P_{pacientId}.json");
            } while (idExists);

            SelectedPacient.Id = pacientId;

            string fileName = $"P_{SelectedPacient.Id}.json";
            string json = JsonSerializer.Serialize(SelectedPacient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(fileName, json);

            ChangeInformationBtn.IsEnabled = true;
            AddInformationBtn.IsEnabled = true;

            MessageBox.Show($"Пациент зарегистрирован.\nID пациента: {SelectedPacient.Id}\nОтветственный врач: {SelectedPacient.LastDoctor}");

            UpdateSystemInfo();
            StatusText.Text = $"Добавлен пациент: {SelectedPacient.LastName} {SelectedPacient.Name}";
        }

        private void ChangeInformationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient.Id > 0)
            {
                string pacientFile = $"P_{SelectedPacient.Id}.json";
                if (File.Exists(pacientFile))
                {
                    string json = File.ReadAllText(pacientFile);
                    var pacient = JsonSerializer.Deserialize<Pacient>(json);

                    SelectedPacient.Diagnosis = "";
                    SelectedPacient.Recommendations = "";

                    pacient.Diagnosis = "";
                    pacient.Recommendations = "";
                    string newJson = JsonSerializer.Serialize(pacient, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(pacientFile, newJson);

                    StatusText.Text = "Медицинские данные очищены";
                }
                else
                {
                    MessageBox.Show("Файл медицинской карты не обнаружен");
                }
            }
            else
            {
                MessageBox.Show("Не выбран пациент");
            }
        }

        private void AddInformationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPacient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента в системе");
                return;
            }

            SelectedPacient.LastDoctor = CurrentDoctor.Id;

            string pacientFile = $"P_{SelectedPacient.Id}.json";
            string json = JsonSerializer.Serialize(SelectedPacient, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(pacientFile, json);

            MessageBox.Show("Медицинская карта обновлена");
            StatusText.Text = "Изменения сохранены в медицинской карте";
        }
    }
}