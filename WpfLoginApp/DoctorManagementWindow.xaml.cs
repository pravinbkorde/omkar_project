using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections.Generic;

namespace WpfLoginApp
{
    // Doctor Model Class
    public class Doctor : INotifyPropertyChanged
    {
        private string _doctorId;
        private string _firstName;
        private string _lastName;
        private string _specialization;
        private string _phoneNumber;
        private string _email;
        private DateTime _dateOfJoining;
        private string _address;
        private string _username;
        private string _password;

        public string DoctorId
        {
            get => _doctorId;
            set { _doctorId = value; OnPropertyChanged(nameof(DoctorId)); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); OnPropertyChanged(nameof(FullName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); OnPropertyChanged(nameof(FullName)); }
        }

        public string Specialization
        {
            get => _specialization;
            set { _specialization = value; OnPropertyChanged(nameof(Specialization)); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public DateTime DateOfJoining
        {
            get => _dateOfJoining;
            set { _dateOfJoining = value; OnPropertyChanged(nameof(DateOfJoining)); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address)); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        public string FullName => $"{FirstName} {LastName}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // SQLite Database Helper Class
    public class SQLiteDatabase
    {
        private readonly string connectionString;
        private readonly string dbPath;

        public SQLiteDatabase()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            dbPath = Path.Combine(appFolder, "HospitalDB.db");
            connectionString = $"Data Source={dbPath};Version=3;";
            InitializeDatabase();
        }

        public void InitializeDatabase()
        {
            try
            {
                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                }

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Drop old table if exists and create new one
                    string dropTable = "DROP TABLE IF EXISTS Doctors";
                    using (var dropCommand = new SQLiteCommand(dropTable, connection))
                    {
                        dropCommand.ExecuteNonQuery();
                    }

                    string createDoctorsTable = @"
                        CREATE TABLE IF NOT EXISTS Doctors (
                            DoctorId TEXT PRIMARY KEY,
                            FirstName TEXT NOT NULL,
                            LastName TEXT NOT NULL,
                            Specialization TEXT,
                            PhoneNumber TEXT,
                            Email TEXT,
                            DateOfJoining TEXT,
                            Address TEXT,
                            Username TEXT NOT NULL UNIQUE,
                            Password TEXT NOT NULL
                        )";

                    using (var command = new SQLiteCommand(createDoctorsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing database: {ex.Message}");
            }
        }

        public string GenerateDoctorId()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string year = DateTime.Now.Year.ToString();

                    // Get the count of doctors created this year
                    string query = $"SELECT COUNT(*) FROM Doctors WHERE DoctorId LIKE 'DOC{year}%'";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return $"DOC{year}{(count + 1).ToString("D3")}"; // Format: DOC2024001
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback to random number if error occurs
                Random rnd = new Random();
                return $"DOC{DateTime.Now.Year}{rnd.Next(100, 999)}";
            }
        }

        public List<Doctor> GetAllDoctors()
        {
            List<Doctor> doctors = new List<Doctor>();

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Doctors ORDER BY DoctorId";

                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new Doctor
                            {
                                DoctorId = reader["DoctorId"]?.ToString() ?? "",
                                FirstName = reader["FirstName"]?.ToString() ?? "",
                                LastName = reader["LastName"]?.ToString() ?? "",
                                Specialization = reader["Specialization"]?.ToString() ?? "",
                                PhoneNumber = reader["PhoneNumber"]?.ToString() ?? "",
                                Email = reader["Email"]?.ToString() ?? "",
                                DateOfJoining = ParseDateTime(reader["DateOfJoining"]?.ToString()),
                                Address = reader["Address"]?.ToString() ?? "",
                                Username = reader["Username"]?.ToString() ?? "",
                                Password = reader["Password"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading doctors: {ex.Message}");
            }

            return doctors;
        }

        public string AddDoctor(Doctor doctor)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Generate Doctor ID
                    doctor.DoctorId = GenerateDoctorId();

                    string query = @"
                        INSERT INTO Doctors (DoctorId, FirstName, LastName, Specialization, PhoneNumber, Email, 
                                           DateOfJoining, Address, Username, Password)
                        VALUES (@DoctorId, @FirstName, @LastName, @Specialization, @PhoneNumber, @Email, 
                                @DateOfJoining, @Address, @Username, @Password)";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorId", doctor.DoctorId);
                        command.Parameters.AddWithValue("@FirstName", doctor.FirstName ?? "");
                        command.Parameters.AddWithValue("@LastName", doctor.LastName ?? "");
                        command.Parameters.AddWithValue("@Specialization", doctor.Specialization ?? "");
                        command.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber ?? "");
                        command.Parameters.AddWithValue("@Email", doctor.Email ?? "");
                        command.Parameters.AddWithValue("@DateOfJoining", doctor.DateOfJoining.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Address", doctor.Address ?? "");
                        command.Parameters.AddWithValue("@Username", doctor.Username ?? "");
                        command.Parameters.AddWithValue("@Password", doctor.Password ?? "");

                        command.ExecuteNonQuery();
                        return doctor.DoctorId;
                    }
                }
            }
            catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE"))
            {
                throw new Exception("A doctor with this username already exists.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding doctor: {ex.Message}");
            }
        }

        public void UpdateDoctor(Doctor doctor)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        UPDATE Doctors 
                        SET FirstName = @FirstName, 
                            LastName = @LastName, 
                            Specialization = @Specialization,
                            PhoneNumber = @PhoneNumber, 
                            Email = @Email, 
                            DateOfJoining = @DateOfJoining, 
                            Address = @Address,
                            Username = @Username,
                            Password = @Password
                        WHERE DoctorId = @DoctorId";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorId", doctor.DoctorId);
                        command.Parameters.AddWithValue("@FirstName", doctor.FirstName ?? "");
                        command.Parameters.AddWithValue("@LastName", doctor.LastName ?? "");
                        command.Parameters.AddWithValue("@Specialization", doctor.Specialization ?? "");
                        command.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber ?? "");
                        command.Parameters.AddWithValue("@Email", doctor.Email ?? "");
                        command.Parameters.AddWithValue("@DateOfJoining", doctor.DateOfJoining.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Address", doctor.Address ?? "");
                        command.Parameters.AddWithValue("@Username", doctor.Username ?? "");
                        command.Parameters.AddWithValue("@Password", doctor.Password ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating doctor: {ex.Message}");
            }
        }

        public void DeleteDoctor(string doctorId)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Doctors WHERE DoctorId = @DoctorId";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DoctorId", doctorId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting doctor: {ex.Message}");
            }
        }

        private DateTime ParseDateTime(string dateString)
        {
            if (string.IsNullOrEmpty(dateString))
                return DateTime.Now;

            if (DateTime.TryParse(dateString, out DateTime result))
                return result;

            return DateTime.Now;
        }
    }

    // Main Doctor Management Window
    public partial class DoctorManagementWindow : Window
    {
        private ObservableCollection<Doctor> doctors;
        private ICollectionView doctorsView;
        private Doctor selectedDoctor;
        private SQLiteDatabase dbHelper;
        private string searchPlaceholder = "Search by name, specialization, or username...";

        public DoctorManagementWindow()
        {
            InitializeComponent();
            dbHelper = new SQLiteDatabase();
            doctors = new ObservableCollection<Doctor>();
            doctorsView = CollectionViewSource.GetDefaultView(doctors);
            dgDoctors.ItemsSource = doctorsView;
            LoadDoctorsFromDatabase();
            UpdateStatistics();
            UpdateTimestamp();
        }

        private void LoadDoctorsFromDatabase()
        {
            try
            {
                doctors.Clear();
                var doctorsList = dbHelper.GetAllDoctors();

                foreach (var doctor in doctorsList)
                {
                    doctors.Add(doctor);
                }

                if (doctors.Count == 0)
                {
                    LoadSampleData();
                }

                UpdateStatistics();
                UpdateTimestamp();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading doctors: {ex.Message}", "Database Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSampleData()
        {
            try
            {
                var sampleDoctors = new[]
                {
                    new Doctor
                    {
                        FirstName = "John",
                        LastName = "Smith",
                        Specialization = "Cardiology",
                        PhoneNumber = "123-456-7890",
                        Email = "john.smith@hospital.com",
                        Username = "jsmith",
                        Password = "password123",
                        DateOfJoining = DateTime.Now.AddYears(-5),
                        Address = "123 Medical Center Dr"
                    },
                    new Doctor
                    {
                        FirstName = "Sarah",
                        LastName = "Johnson",
                        Specialization = "Pediatrics",
                        PhoneNumber = "123-456-7891",
                        Email = "sarah.johnson@hospital.com",
                        Username = "sjohnson",
                        Password = "password123",
                        DateOfJoining = DateTime.Now.AddYears(-3),
                        Address = "456 Health Ave"
                    },
                    new Doctor
                    {
                        FirstName = "Michael",
                        LastName = "Brown",
                        Specialization = "Surgery",
                        PhoneNumber = "123-456-7892",
                        Email = "michael.brown@hospital.com",
                        Username = "mbrown",
                        Password = "password123",
                        DateOfJoining = DateTime.Now.AddYears(-7),
                        Address = "789 Surgery Lane"
                    }
                };

                foreach (var doctor in sampleDoctors)
                {
                    try
                    {
                        string newId = dbHelper.AddDoctor(doctor);
                        doctor.DoctorId = newId;
                        doctors.Add(doctor);
                    }
                    catch
                    {
                        // Silently handle duplicates
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sample data error: {ex.Message}");
            }
        }

        private void UpdateStatistics()
        {
            txtTotalDoctors.Text = doctors.Count.ToString();

            var specialists = doctors.Where(d => !string.IsNullOrEmpty(d.Specialization)
                && d.Specialization != "General Medicine").Count();
            txtSpecialists.Text = specialists.ToString();

            var specializations = doctors.Where(d => !string.IsNullOrEmpty(d.Specialization))
                .Select(d => d.Specialization).Distinct().Count();
            txtDepartments.Text = specializations.ToString();

            txtAvailable.Text = Math.Max(0, doctors.Count - 2).ToString();
        }

        private void UpdateTimestamp()
        {
            if (txtLastUpdated != null)
            {
                txtLastUpdated.Text = $"Last updated: {DateTime.Now:dd MMM yyyy, hh:mm tt}";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void AddDoctorButton_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new Window
            {
                Title = "Add New Doctor",
                Width = 500,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ShowInTaskbar = false
            };

            var mainGrid = new Grid { Background = new SolidColorBrush(Color.FromRgb(240, 244, 248)) };
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stackPanel = new StackPanel { Margin = new Thickness(20) };

            var txtFirstName = CreateInputField(stackPanel, "First Name *");
            var txtLastName = CreateInputField(stackPanel, "Last Name *");
            var txtSpecialization = CreateInputField(stackPanel, "Specialization *");
            var txtUsername = CreateInputField(stackPanel, "Username *");
            var txtPassword = CreatePasswordField(stackPanel, "Password *");
            var txtPhone = CreateInputField(stackPanel, "Phone Number");
            var txtEmail = CreateInputField(stackPanel, "Email");
            var dpJoining = CreateDatePicker(stackPanel, "Date of Joining");
            var txtAddress = CreateInputField(stackPanel, "Address", true);

            scrollViewer.Content = stackPanel;
            Grid.SetRow(scrollViewer, 0);
            mainGrid.Children.Add(scrollViewer);

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(20)
            };

            var btnSave = new Button
            {
                Content = "Save",
                Width = 100,
                Height = 38,
                Background = new SolidColorBrush(Color.FromRgb(16, 185, 129)),
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 10, 0)
            };

            var btnCancel = new Button
            {
                Content = "Cancel",
                Width = 100,
                Height = 38,
                Background = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                Foreground = Brushes.White
            };

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtSpecialization.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Please fill all required fields!", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    var newDoctor = new Doctor
                    {
                        FirstName = txtFirstName.Text.Trim(),
                        LastName = txtLastName.Text.Trim(),
                        Specialization = txtSpecialization.Text.Trim(),
                        Username = txtUsername.Text.Trim(),
                        Password = txtPassword.Password,
                        PhoneNumber = txtPhone.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        DateOfJoining = dpJoining.SelectedDate ?? DateTime.Now,
                        Address = txtAddress.Text.Trim()
                    };

                    string newId = dbHelper.AddDoctor(newDoctor);
                    newDoctor.DoctorId = newId;
                    doctors.Add(newDoctor);

                    UpdateStatistics();
                    UpdateTimestamp();

                    MessageBox.Show($"Doctor {newDoctor.FullName} added successfully!\nDoctor ID: {newId}",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    addWindow.DialogResult = true;
                    addWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            btnCancel.Click += (s, ev) =>
            {
                addWindow.DialogResult = false;
                addWindow.Close();
            };

            buttonPanel.Children.Add(btnSave);
            buttonPanel.Children.Add(btnCancel);

            Grid.SetRow(buttonPanel, 1);
            mainGrid.Children.Add(buttonPanel);

            addWindow.Content = mainGrid;
            addWindow.ShowDialog();
        }

        private TextBox CreateInputField(StackPanel parent, string label, bool multiline = false)
        {
            parent.Children.Add(new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 0, 0, 5),
                FontSize = 12
            });

            var textBox = new TextBox
            {
                Height = multiline ? 60 : 38,
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15)
            };

            if (multiline)
            {
                textBox.TextWrapping = TextWrapping.Wrap;
                textBox.AcceptsReturn = true;
            }

            parent.Children.Add(textBox);
            return textBox;
        }

        private PasswordBox CreatePasswordField(StackPanel parent, string label)
        {
            parent.Children.Add(new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 0, 0, 5),
                FontSize = 12
            });

            var passwordBox = new PasswordBox
            {
                Height = 38,
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15)
            };

            parent.Children.Add(passwordBox);
            return passwordBox;
        }

        private DatePicker CreateDatePicker(StackPanel parent, string label)
        {
            parent.Children.Add(new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 0, 0, 5),
                FontSize = 12
            });

            var datePicker = new DatePicker
            {
                Height = 38,
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15),
                SelectedDate = DateTime.Now
            };

            parent.Children.Add(datePicker);
            return datePicker;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text != searchPlaceholder)
            {
                ApplyFilters();
            }
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text == searchPlaceholder)
            {
                txtSearch.Text = "";
                txtSearch.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = searchPlaceholder;
                txtSearch.Foreground = new SolidColorBrush(Color.FromRgb(156, 163, 175));
            }
        }

        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctorsFromDatabase();
            txtSearch.Text = searchPlaceholder;
            txtSearch.Foreground = new SolidColorBrush(Color.FromRgb(156, 163, 175));
            cmbFilter.SelectedIndex = 0;
            MessageBox.Show("Data refreshed successfully!", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ApplyFilters()
        {
            if (doctorsView == null) return;

            doctorsView.Filter = doctor =>
            {
                var d = doctor as Doctor;
                if (d == null) return false;

                bool matchesSearch = true;
                if (!string.IsNullOrWhiteSpace(txtSearch?.Text) && txtSearch.Text != searchPlaceholder)
                {
                    string searchText = txtSearch.Text.ToLower();
                    matchesSearch = d.FirstName?.ToLower().Contains(searchText) == true ||
                                   d.LastName?.ToLower().Contains(searchText) == true ||
                                   d.FullName?.ToLower().Contains(searchText) == true ||
                                   d.Specialization?.ToLower().Contains(searchText) == true ||
                                   d.Username?.ToLower().Contains(searchText) == true ||
                                   d.Email?.ToLower().Contains(searchText) == true;
                }

                bool matchesSpecialization = true;
                if (cmbFilter?.SelectedItem is ComboBoxItem selectedItem &&
                    selectedItem.Content.ToString() != "All Specializations")
                {
                    matchesSpecialization = d.Specialization == selectedItem.Content.ToString();
                }

                return matchesSearch && matchesSpecialization;
            };

            doctorsView.Refresh();
            UpdateStatistics();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var doctor = button?.Tag as Doctor;

            if (doctor == null) return;

            var editWindow = new Window
            {
                Title = "Edit Doctor",
                Width = 500,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ShowInTaskbar = false
            };

            var mainGrid = new Grid { Background = new SolidColorBrush(Color.FromRgb(240, 244, 248)) };
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stackPanel = new StackPanel { Margin = new Thickness(20) };

            // Doctor ID (Read-only)
            stackPanel.Children.Add(new TextBlock
            {
                Text = "Doctor ID",
                Margin = new Thickness(0, 0, 0, 5),
                FontSize = 12
            });
            var txtDoctorId = new TextBox
            {
                Text = doctor.DoctorId,
                Height = 38,
                Padding = new Thickness(10, 8, 10, 8),
                Margin = new Thickness(0, 0, 0, 15),
                IsReadOnly = true,
                Background = new SolidColorBrush(Color.FromRgb(229, 231, 235))
            };
            stackPanel.Children.Add(txtDoctorId);

            var txtFirstName = CreateInputField(stackPanel, "First Name *");
            txtFirstName.Text = doctor.FirstName;

            var txtLastName = CreateInputField(stackPanel, "Last Name *");
            txtLastName.Text = doctor.LastName;

            var txtSpecialization = CreateInputField(stackPanel, "Specialization *");
            txtSpecialization.Text = doctor.Specialization;

            var txtUsername = CreateInputField(stackPanel, "Username *");
            txtUsername.Text = doctor.Username;

            var txtPassword = CreatePasswordField(stackPanel, "Password *");
            txtPassword.Password = doctor.Password;

            var txtPhone = CreateInputField(stackPanel, "Phone Number");
            txtPhone.Text = doctor.PhoneNumber;

            var txtEmail = CreateInputField(stackPanel, "Email");
            txtEmail.Text = doctor.Email;

            var dpJoining = CreateDatePicker(stackPanel, "Date of Joining");
            dpJoining.SelectedDate = doctor.DateOfJoining;

            var txtAddress = CreateInputField(stackPanel, "Address", true);
            txtAddress.Text = doctor.Address;

            scrollViewer.Content = stackPanel;
            Grid.SetRow(scrollViewer, 0);
            mainGrid.Children.Add(scrollViewer);

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(20)
            };

            var btnSave = new Button
            {
                Content = "Save Changes",
                Width = 120,
                Height = 38,
                Background = new SolidColorBrush(Color.FromRgb(6, 182, 212)),
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 10, 0)
            };

            var btnCancel = new Button
            {
                Content = "Cancel",
                Width = 100,
                Height = 38,
                Background = new SolidColorBrush(Color.FromRgb(107, 114, 128)),
                Foreground = Brushes.White
            };

            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtSpecialization.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Please fill all required fields!", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    doctor.FirstName = txtFirstName.Text.Trim();
                    doctor.LastName = txtLastName.Text.Trim();
                    doctor.Specialization = txtSpecialization.Text.Trim();
                    doctor.Username = txtUsername.Text.Trim();
                    doctor.Password = txtPassword.Password;
                    doctor.PhoneNumber = txtPhone.Text.Trim();
                    doctor.Email = txtEmail.Text.Trim();
                    doctor.DateOfJoining = dpJoining.SelectedDate ?? DateTime.Now;
                    doctor.Address = txtAddress.Text.Trim();

                    dbHelper.UpdateDoctor(doctor);
                    doctorsView.Refresh();
                    UpdateStatistics();
                    UpdateTimestamp();

                    MessageBox.Show("Doctor updated successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    editWindow.DialogResult = true;
                    editWindow.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            };

            btnCancel.Click += (s, ev) =>
            {
                editWindow.DialogResult = false;
                editWindow.Close();
            };

            buttonPanel.Children.Add(btnSave);
            buttonPanel.Children.Add(btnCancel);

            Grid.SetRow(buttonPanel, 1);
            mainGrid.Children.Add(buttonPanel);

            editWindow.Content = mainGrid;
            editWindow.ShowDialog();
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var doctor = button?.Tag as Doctor;

            if (doctor == null) return;

            var viewDetails = $"DOCTOR DETAILS\n" +
                             $"=====================================\n\n" +
                             $"Name: Dr. {doctor.FullName}\n" +
                             $"Doctor ID: {doctor.DoctorId}\n" +
                             $"Username: {doctor.Username}\n" +
                             $"Specialization: {doctor.Specialization}\n" +
                             $"Phone: {doctor.PhoneNumber}\n" +
                             $"Email: {doctor.Email}\n" +
                             $"Date of Joining: {doctor.DateOfJoining:dd MMM yyyy}\n" +
                             $"Address: {doctor.Address}\n" +
                             $"\n=====================================\n" +
                             $"Experience: {(DateTime.Now - doctor.DateOfJoining).Days / 365} years";

            MessageBox.Show(viewDetails, "Doctor Details",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var doctor = button?.Tag as Doctor;

            if (doctor == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete Dr. {doctor.FullName}?\n\n" +
                $"Doctor ID: {doctor.DoctorId}\n" +
                $"Specialization: {doctor.Specialization}\n\n" +
                "This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    dbHelper.DeleteDoctor(doctor.DoctorId);
                    doctors.Remove(doctor);

                    UpdateStatistics();
                    UpdateTimestamp();

                    MessageBox.Show("Doctor deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DgDoctors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedDoctor = dgDoctors.SelectedItem as Doctor;
        }
    }
}