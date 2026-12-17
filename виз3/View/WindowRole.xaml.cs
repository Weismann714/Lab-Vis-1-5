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
    }
}