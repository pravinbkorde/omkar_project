using System.Windows;

namespace WpfLoginApp
{
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            // Open Patient Management Window
            PatientManagementWindow patientManagementWindow = new PatientManagementWindow();
            patientManagementWindow.Show();
            this.Close();
        }

        private void Appointments_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Appointments Module", "Navigation",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OPD_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Out-Patient Department", "Navigation",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void IPD_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("In-Patient Department", "Navigation",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Billing_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Billing Module", "Navigation",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            DoctorManagementWindow doctorManagementWindow = new DoctorManagementWindow();
            doctorManagementWindow.Show();
            this.Close();
        }
    }
}