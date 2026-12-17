using System.Windows;
using WpfApp.ViewModel;

namespace WpfApp.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            DataContext = new PersonViewModel();
        }
    }
}