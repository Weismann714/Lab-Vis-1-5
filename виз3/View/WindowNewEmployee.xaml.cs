using System.Windows;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
            RoleViewModel roleVm = new RoleViewModel();
            CbRole.ItemsSource = roleVm.ListRole;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}