using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace WpfMasterDetailApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Student> _students;
        private Student _selectedStudent;

        public ObservableCollection<Student> Students
        {
            get => _students;
            set
            {
                _students = value;
                OnPropertyChanged(nameof(Students));
            }
        }

        public Student SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                _selectedStudent = value;
                OnPropertyChanged(nameof(SelectedStudent));
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // Инициализация тестовыми данными
            _students = new ObservableCollection<Student>
            {
                new Student { FirstName = "Иван", LastName = "Петров", Age = 20, Group = "ПИ-31" },
                new Student { FirstName = "Мария", LastName = "Иванова", Age = 19, Group = "ПИ-32" },
                new Student { FirstName = "Алексей", LastName = "Сидоров", Age = 21, Group = "ПИ-31" },
                new Student { FirstName = "Екатерина", LastName = "Смирнова", Age = 20, Group = "ПИ-33" }
            };
            Students = _students;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtNewFirstName.Text))
            {
                txtStatus.Text = "Ошибка: Введите имя!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewLastName.Text))
            {
                txtStatus.Text = "Ошибка: Введите фамилию!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!int.TryParse(txtNewAge.Text, out int age) || age <= 0 || age > 120)
            {
                txtStatus.Text = "Ошибка: Введите корректный возраст (1-120)!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewGroup.Text))
            {
                txtStatus.Text = "Ошибка: Введите группу!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Добавление нового студента
            var newStudent = new Student
            {
                FirstName = txtNewFirstName.Text.Trim(),
                LastName = txtNewLastName.Text.Trim(),
                Age = age,
                Group = txtNewGroup.Text.Trim()
            };

            Students.Add(newStudent);

            // Очистка полей
            txtNewFirstName.Text = "";
            txtNewLastName.Text = "";
            txtNewAge.Text = "";
            txtNewGroup.Text = "";

            txtStatus.Text = "✅ Студент успешно добавлен!";
            txtStatus.Foreground = System.Windows.Media.Brushes.Green;

            // Автоматически выбираем добавленного студента
            SelectedStudent = newStudent;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent == null)
            {
                txtStatus.Text = "Ошибка: Выберите студента для удаления!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            var result = MessageBox.Show($"Удалить студента {SelectedStudent.FullName}?",
                                         "Подтверждение удаления",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Students.Remove(SelectedStudent);
                txtStatus.Text = $"✅ Студент {SelectedStudent.FullName} удалён!";
                txtStatus.Foreground = System.Windows.Media.Brushes.Green;
                SelectedStudent = Students.FirstOrDefault();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}