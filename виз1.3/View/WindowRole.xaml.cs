using System.Windows;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            DataContext = new RoleViewModel();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}