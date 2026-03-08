using _12trpo.Data;
using _12trpo.Service;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace _12trpo.Pages
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UsersService service { get; set; } = new();
        public User? user { get; set; } = null;
        public Role ?role { get; set; } = null;
        public MainPage()
        {
            InitializeComponent();
            service.GetAll();
        }

        public void go_form(object sender, EventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }

        public void Edit(object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(user));
        }
        public void go_profile(object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (user.UserProfile == null)
            {
                if (MessageBox.Show("У пользователя нет профиля, создать новый?", "Пустой профиль",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    user.UserProfile = new UserProfile();
                    user.HaveProfile = true;
                    Manager._user = user;
                    NavigationService.Navigate(new Profile(user));
                }
            }
            else
            {
                Manager._user = user;
                NavigationService.Navigate(new Profile(user));
            }

        }
        
             public void go_roles(object sender, EventArgs e)
        {
            if (user != null) {
                role = user.Role;
            }
            NavigationService.Navigate(new RolesForm());
        }
        public void remove(object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
        }

        private void go_groups(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GroupsPage());

        }
    }
}