using System.Windows;
using WpfApp.Helper;
using WpfApp.View;

namespace WpfApp.ViewModel
{
    public class MainWindowViewModel
    {
        private RelayCommand openEmployee;
        public RelayCommand OpenEmployee
        {
            get
            {
                return openEmployee ??
                (openEmployee = new RelayCommand(obj =>
                {
                    WindowEmployee wnEmployee = new WindowEmployee
                    {
                        Title = "Сотрудники"
                    };
                    wnEmployee.ShowDialog();
                }));
            }
        }
        
        private RelayCommand openRole;
        public RelayCommand OpenRole
        {
            get
            {
                return openRole ??
                (openRole = new RelayCommand(obj =>
                {
                    WindowRole wnRole = new WindowRole
                    {
                        Title = "Должности"
                    };
                    wnRole.ShowDialog();
                }));
            }
        }
        
        private RelayCommand exitApp;
        public RelayCommand ExitApp
        {
            get
            {
                return exitApp ??
                (exitApp = new RelayCommand(obj =>
                {
                    Application.Current.Shutdown();
                }));
            }
        }
    }
}