using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfLoginApp
{
    public partial class PatientManagementWindow : Window
    {
        private List<Patient> allPatients;

        public PatientManagementWindow()
        {
            InitializeComponent();

            // Initialize the list first
            allPatients = new List<Patient>();

            // Load patients after window is fully loaded
            this.Loaded += PatientManagementWindow_Loaded;
        }

        private void PatientManagementWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPatients();
        }

        private void LoadPatients()
        {
            try
            {
                // Get all patients from database
                allPatients = DatabaseHelper.GetAllPatients();

                // Check if allPatients is null
                if (allPatients == null)
                {
                    allPatients = new List<Patient>();
                    Console.WriteLine("⚠ No patients found in database");
                }

                // Check if dgPatients exists
                if (dgPatients == null)
                {
                    Console.WriteLine("ERROR: dgPatients DataGrid is null!");
                    MessageBox.Show("Error: DataGrid not initialized properly!", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Bind to DataGrid
                dgPatients.ItemsSource = null; // Clear first
                dgPatients.ItemsSource = allPatients;

                // Update statistics
                UpdateStatistics();

                // Update subtitle
                if (txtSubtitle != null)
                {
                    txtSubtitle.Text = $"Total {allPatients.Count} patient(s) in the system";
                }

                Console.WriteLine($"✓ Loaded {allPatients.Count} patients from database");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}\n\nStack Trace: {ex.StackTrace}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Initialize empty list on error
                allPatients = new List<Patient>();
                if (dgPatients != null)
                {
                    dgPatients.ItemsSource = allPatients;
                }
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                if (allPatients == null)
                {
                    allPatients = new List<Patient>();
                }

                // Total patients
                if (txtTotalPatients != null)
                {
                    txtTotalPatients.Text = allPatients.Count.ToString();
                }

                // Male patients
                int maleCount = allPatients.Count(p => p.Gender?.ToLower() == "male");
                if (txtMalePatients != null)
                {
                    txtMalePatients.Text = maleCount.ToString();
                }

                // Female patients
                int femaleCount = allPatients.Count(p => p.Gender?.ToLower() == "female");
                if (txtFemalePatients != null)
                {
                    txtFemalePatients.Text = femaleCount.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating statistics: {ex.Message}");
            }
        }

        private void AddPatientButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Open Add Patient Window
                AddPatientWindow addPatientWindow = new AddPatientWindow();
                addPatientWindow.ShowDialog(); // Use ShowDialog for modal

                // Refresh patient list after adding
                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Add Patient window: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Clear search box
                if (txtSearch != null)
                {
                    txtSearch.Text = "Search by name, phone, or email...";
                }

                // Reload patients
                LoadPatients();

                MessageBox.Show("Patient list refreshed successfully!", "Refresh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (txtSearch == null || dgPatients == null || allPatients == null)
                    return;

                string searchTerm = txtSearch.Text.Trim();

                // Ignore placeholder text
                if (searchTerm == "Search by name, phone, or email..." || string.IsNullOrWhiteSpace(searchTerm))
                {
                    dgPatients.ItemsSource = null;
                    dgPatients.ItemsSource = allPatients;

                    if (txtSubtitle != null)
                    {
                        txtSubtitle.Text = $"Total {allPatients.Count} patient(s) in the system";
                    }
                    return;
                }

                // Filter patients
                var filteredPatients = allPatients.Where(p =>
                    (p.FullName != null && p.FullName.ToLower().Contains(searchTerm.ToLower())) ||
                    (p.Phone != null && p.Phone.Contains(searchTerm)) ||
                    (!string.IsNullOrEmpty(p.Email) && p.Email.ToLower().Contains(searchTerm.ToLower()))
                ).ToList();

                dgPatients.ItemsSource = null;
                dgPatients.ItemsSource = filteredPatients;

                // Update subtitle
                if (txtSubtitle != null)
                {
                    txtSubtitle.Text = $"Found {filteredPatients.Count} patient(s) matching '{searchTerm}'";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching: {ex.Message}");
            }
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn != null && btn.Tag != null)
                {
                    int patientId = Convert.ToInt32(btn.Tag);
                    Patient patient = DatabaseHelper.GetPatientById(patientId);

                    if (patient != null)
                    {
                        // Show patient details
                        ShowPatientDetails(patient);
                    }
                    else
                    {
                        MessageBox.Show("Patient not found!", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing patient: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowPatientDetails(Patient patient)
        {
            try
            {
                string details = $"PATIENT DETAILS\n\n" +
                               $"ID: {patient.Id}\n" +
                               $"Name: {patient.FullName}\n" +
                               $"Age: {patient.Age} years\n" +
                               $"Gender: {patient.Gender}\n" +
                               $"Date of Birth: {patient.DateOfBirth:dd/MM/yyyy}\n\n" +
                               $"Phone: {patient.Phone}\n" +
                               $"Email: {(string.IsNullOrEmpty(patient.Email) ? "Not provided" : patient.Email)}\n" +
                               $"Address: {(string.IsNullOrEmpty(patient.Address) ? "Not provided" : patient.Address)}\n\n" +
                               $"Guardian: {(string.IsNullOrEmpty(patient.GuardianName) ? "Not provided" : patient.GuardianName)}\n" +
                               $"Guardian Phone: {(string.IsNullOrEmpty(patient.GuardianPhone) ? "Not provided" : patient.GuardianPhone)}\n\n" +
                               $"Blood Group: {patient.BloodGroup}\n" +
                               $"Emergency Contact: {(string.IsNullOrEmpty(patient.EmergencyContact) ? "Not provided" : patient.EmergencyContact)}\n" +
                               $"Medical History: {(string.IsNullOrEmpty(patient.MedicalHistory) ? "Not provided" : patient.MedicalHistory)}\n\n" +
                               $"Created: {patient.CreatedDate:dd/MM/yyyy HH:mm:ss}";

                MessageBox.Show(details, $"Patient Details - {patient.FullName}",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Also print to console
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.WriteLine($"VIEWING PATIENT DETAILS - ID: {patient.Id}");
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.WriteLine(details);
                Console.WriteLine("═══════════════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error showing patient details: {ex.Message}");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn != null && btn.Tag != null)
                {
                    int patientId = Convert.ToInt32(btn.Tag);
                    Patient patient = DatabaseHelper.GetPatientById(patientId);

                    if (patient != null)
                    {
                        // Confirm deletion
                        MessageBoxResult result = MessageBox.Show(
                            $"Are you sure you want to delete patient '{patient.FullName}'?\n\n" +
                            $"ID: {patient.Id}\n" +
                            $"Age: {patient.Age} years\n" +
                            $"Phone: {patient.Phone}\n\n" +
                            $"This action cannot be undone!",
                            "Confirm Delete",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            // Delete from database
                            bool deleted = DatabaseHelper.DeletePatient(patientId);

                            if (deleted)
                            {
                                MessageBox.Show($"Patient '{patient.FullName}' deleted successfully!",
                                    "Delete Successful",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                                Console.WriteLine($"✓ Patient ID {patientId} ({patient.FullName}) deleted from database");

                                // Refresh list
                                LoadPatients();
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete patient!", "Error",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Patient not found!", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting patient: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Go back to Dashboard
                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error going back: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Handle search box focus
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSearch != null && txtSearch.Text == "Search by name, phone, or email...")
                {
                    txtSearch.Text = "";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error on focus: {ex.Message}");
            }
        }

        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSearch != null && string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search by name, phone, or email...";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error on lost focus: {ex.Message}");
            }
        }
    }
}