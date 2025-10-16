using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfAppEmployees
{
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
        }
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTBX.Text.Trim();
            DateTime dateOfBirth = DateOfBirthDP.SelectedDate ?? DateTime.MinValue;
            string inn = INNTBX.Text.Trim();
            string passport = PassportTBX.Text.Trim();
            string phone = PhoneTBX.Text.Trim();
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dateOfBirth == DateTime.MinValue)
            {
                MessageBox.Show("Выберите дату рождения", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(inn))
            {
                MessageBox.Show("Введите ИНН", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(passport))
            {
                MessageBox.Show("Введите паспорт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(inn, @"^\d{12}$"))
            {
                MessageBox.Show("ИНН должен содержать 12 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(passport, @"^\d{10}$|^\d{2}\s\d{2}\s\d{6}$"))
            {
                MessageBox.Show("Паспорт должен быть 10 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^(\+7|8)\d{10}$"))
            {
                MessageBox.Show("Номер телефона должен начинаться с +7 или 8 и содержать 11 цифр", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string gender = "";
            if (MaleRB.IsChecked == true)
                gender = "Мужской";
            else if (FemaleRB.IsChecked == true)
                gender = "Женский";
            else
            {
                MessageBox.Show("Выберите пол", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var employee = new Employee(fullName, dateOfBirth, inn, passport, phone, gender);
            EmployeeManager.Employees.Add(employee);

            MessageBox.Show($"Сотрудник {fullName} успешно добавлен!", "Добавлен", MessageBoxButton.OK, MessageBoxImage.Information);

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
