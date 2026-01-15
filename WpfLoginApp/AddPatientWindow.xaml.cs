using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace WpfLoginApp
{
    public partial class AddPatientWindow : Window
    {
        public AddPatientWindow()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Set default values
            cmbGender.SelectedIndex = 0;
            cmbBloodGroup.SelectedIndex = 0;

            // Add input restrictions
            txtPhone.PreviewTextInput += NumberOnly_PreviewTextInput;
            txtGuardianPhone.PreviewTextInput += NumberOnly_PreviewTextInput;
            txtEmergencyContact.PreviewTextInput += NumberOnly_PreviewTextInput;
        }

        // Allow only numbers for phone fields
        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        // Show Patient Form when Add Patient button is clicked
        private void ShowPatientForm_Click(object sender, RoutedEventArgs e)
        {
            // Hide initial view and show form
            InitialView.Visibility = Visibility.Collapsed;
            FormView.Visibility = Visibility.Visible;

            // Update header
            txtHeaderTitle.Text = "Add New Patient";
            txtHeaderSubtitle.Text = "Fill in the patient information below";

            // Set focus to first field
            txtFirstName.Focus();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Check if form is visible
            if (FormView.Visibility == Visibility.Visible)
            {
                // Ask for confirmation if form has data
                if (HasFormData())
                {
                    MessageBoxResult result = MessageBox.Show(
                        "You have unsaved changes. Are you sure you want to go back?",
                        "Confirm",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                        return;
                }

                // Go back to initial view
                FormView.Visibility = Visibility.Collapsed;
                InitialView.Visibility = Visibility.Visible;
                txtHeaderTitle.Text = "Patient Management";
                txtHeaderSubtitle.Text = "Manage patient information";
                ClearFormFields();
            }
            else
            {
                // Close this window
                this.Close();
            }
        }

        // Check if form has any data
        private bool HasFormData()
        {
            return !string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                   !string.IsNullOrWhiteSpace(txtLastName.Text) ||
                   dpDateOfBirth.SelectedDate != null ||
                   cmbGender.SelectedIndex > 0 ||
                   !string.IsNullOrWhiteSpace(txtPhone.Text) ||
                   !string.IsNullOrWhiteSpace(txtEmail.Text) ||
                   !string.IsNullOrWhiteSpace(txtAddress.Text);
        }

        private void ClearForm_Click(object sender, RoutedEventArgs e)
        {
            // Clear all form fields
            ClearFormFields();

            // Set focus to first field
            txtFirstName.Focus();

            ShowNotification("Form cleared successfully!", "Clear Form", MessageBoxImage.Information);
        }

        private void SubmitPatient_Click(object sender, RoutedEventArgs e)
        {
            // Validate required fields
            if (!ValidateForm())
                return;

            // If validation passes, save patient
            SavePatient();
        }

        private bool ValidateForm()
        {
            // First Name validation
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                ShowValidationError("Please enter First Name!", txtFirstName);
                return false;
            }

            // Last Name validation
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowValidationError("Please enter Last Name!", txtLastName);
                return false;
            }

            // Date of Birth validation
            if (dpDateOfBirth.SelectedDate == null)
            {
                ShowValidationError("Please select Date of Birth!", dpDateOfBirth);
                return false;
            }

            // Check if date is in the future
            if (dpDateOfBirth.SelectedDate > DateTime.Now)
            {
                ShowValidationError("Date of Birth cannot be in the future!", dpDateOfBirth);
                return false;
            }

            // Gender validation
            if (cmbGender.SelectedIndex == 0)
            {
                ShowValidationError("Please select Gender!", cmbGender);
                return false;
            }

            // Phone number validation
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                ShowValidationError("Please enter Phone Number!", txtPhone);
                return false;
            }

            if (txtPhone.Text.Length < 10)
            {
                ShowValidationError("Phone Number must be at least 10 digits!", txtPhone);
                return false;
            }

            // Email validation (optional but must be valid if provided)
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!IsValidEmail(txtEmail.Text))
                {
                    ShowValidationError("Please enter a valid Email Address!", txtEmail);
                    return false;
                }
            }

            // Guardian phone validation (optional but must be valid if provided)
            if (!string.IsNullOrWhiteSpace(txtGuardianPhone.Text) && txtGuardianPhone.Text.Length < 10)
            {
                ShowValidationError("Guardian Phone Number must be at least 10 digits!", txtGuardianPhone);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void ShowValidationError(string message, System.Windows.Controls.Control control)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            control.Focus();
        }

        private void ShowNotification(string message, string title, MessageBoxImage icon)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        private void SavePatient()
        {
            try
            {
                // Create Patient object
                Patient patient = new Patient
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    DateOfBirth = dpDateOfBirth.SelectedDate.Value,
                    Gender = (cmbGender.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    GuardianName = txtGuardianName.Text.Trim(),
                    GuardianPhone = txtGuardianPhone.Text.Trim(),
                    BloodGroup = (cmbBloodGroup.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString(),
                    EmergencyContact = txtEmergencyContact.Text.Trim(),
                    MedicalHistory = txtMedicalHistory.Text.Trim(),
                    CreatedDate = DateTime.Now
                };

                // Save to database
                bool saved = DatabaseHelper.AddPatient(patient);

                if (saved)
                {
                    // Print to console
                    PrintPatientToConsole(patient);

                    // Show success message
                    MessageBoxResult result = MessageBox.Show(
                        $"✓ Patient '{patient.FullName}' has been added successfully!\n\n" +
                        $"Patient ID: {patient.Id}\n" +
                        $"Age: {patient.Age} years\n" +
                        $"Gender: {patient.Gender}\n" +
                        $"Phone: {patient.Phone}\n\n" +
                        $"The patient has been saved to the database.\n\n" +
                        $"Do you want to add another patient?",
                        "Patient Added Successfully",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Clear form for new entry
                        ClearFormFields();

                        // Reset to initial view
                        FormView.Visibility = Visibility.Collapsed;
                        InitialView.Visibility = Visibility.Visible;
                        txtHeaderTitle.Text = "Patient Management";
                        txtHeaderSubtitle.Text = "Manage patient information";
                    }
                    else
                    {
                        // Close window and return to patient list
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to save patient to database.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                MessageBox.Show($"Error saving patient: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintPatientToConsole(Patient patient)
        {
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("         PATIENT SAVED TO DATABASE - DETAILS              ");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine();

            Console.WriteLine("📋 DATABASE INFO:");
            Console.WriteLine($"   Patient ID         : {patient.Id}");
            Console.WriteLine($"   Record Created     : {patient.CreatedDate:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();

            Console.WriteLine("📋 PERSONAL INFORMATION:");
            Console.WriteLine($"   First Name         : {patient.FirstName}");
            Console.WriteLine($"   Last Name          : {patient.LastName}");
            Console.WriteLine($"   Full Name          : {patient.FullName}");
            Console.WriteLine($"   Date of Birth      : {patient.DateOfBirth:dd/MM/yyyy}");
            Console.WriteLine($"   Age                : {patient.Age} years");
            Console.WriteLine($"   Gender             : {patient.Gender}");
            Console.WriteLine($"   Phone Number       : {patient.Phone}");
            Console.WriteLine($"   Email              : {(string.IsNullOrEmpty(patient.Email) ? "Not provided" : patient.Email)}");
            Console.WriteLine($"   Address            : {(string.IsNullOrEmpty(patient.Address) ? "Not provided" : patient.Address)}");
            Console.WriteLine();

            Console.WriteLine("👨‍👩‍👧 GUARDIAN INFORMATION:");
            Console.WriteLine($"   Guardian Name      : {(string.IsNullOrEmpty(patient.GuardianName) ? "Not provided" : patient.GuardianName)}");
            Console.WriteLine($"   Guardian Phone     : {(string.IsNullOrEmpty(patient.GuardianPhone) ? "Not provided" : patient.GuardianPhone)}");
            Console.WriteLine();

            Console.WriteLine("🏥 MEDICAL INFORMATION:");
            Console.WriteLine($"   Blood Group        : {patient.BloodGroup}");
            Console.WriteLine($"   Emergency Contact  : {(string.IsNullOrEmpty(patient.EmergencyContact) ? "Not provided" : patient.EmergencyContact)}");
            Console.WriteLine($"   Medical History    : {(string.IsNullOrEmpty(patient.MedicalHistory) ? "Not provided" : patient.MedicalHistory)}");
            Console.WriteLine();

            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine($"✓ Total Patients in Database: {DatabaseHelper.GetTotalPatientCount()}");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine();
        }

        private void ClearFormFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            dpDateOfBirth.SelectedDate = null;
            cmbGender.SelectedIndex = 0;
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtGuardianName.Clear();
            txtGuardianPhone.Clear();
            cmbBloodGroup.SelectedIndex = 0;
            txtEmergencyContact.Clear();
            txtMedicalHistory.Clear();
        }

        // Optional: Handle keyboard shortcuts
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Key == Key.Escape)
            {
                BackButton_Click(null, null);
            }
            else if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (FormView.Visibility == Visibility.Visible)
                {
                    SubmitPatient_Click(null, null);
                }
            }
        }
    }
}