using _12trpo.Data;
using _12trpo.Service;
using System.Diagnostics.Eventing.Reader;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
namespace _12trpo.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page
    {
        private UsersService _service = new();
        public User _user = new();
        public User user = new();
        private bool isEdit = false;
        private User temp = new User();
        public StudentFormPage(User? _editStudent = null)
        {
            InitializeComponent();
            
            if (_editStudent != null)
            {
                HaveProfile.Visibility = Visibility.Hidden;
                _user = _editStudent;
                isEdit = true;
                if (_user.Role != null && RolesService.Roles != null)
                {
                    _user.Role = RolesService.Roles.FirstOrDefault(r => r.Id == _user.Role.Id);
                }
                

            }
            DataContext = _user;
            temp.Login = _user.Login;
            temp.Password = _user.Password;
            temp.Email = _user.Email;
            temp.Name = _user.Name;
            temp.Role = _user.Role;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            
            if (_user.Login == "" || _user.Password == "" || _user.Email == "" || _user.Name == ""||!(RolesService.Roles.Contains(_user.Role)))
            {
                MessageBox.Show("Заполните все поля");
                    return;
            }
            else if(_user.Login == null || _user.Password == null || _user.Email == null)
            {
                MessageBox.Show("Исправьте ошибки валидации!");

                return;
            }
           if (Validation.GetHasError(LoginTB))
            {
                MessageBox.Show("Исправьте ошибки валидации!");
                return;
            }
            if (HaveProfile.IsChecked == true)
            {
                _user.UserProfile = new();
            }
            if (!isEdit)
            {
                _user.UserProfile = null;
                _service.Add(_user);
                NavigationService.GoBack();

            }
            else if (isEdit && _user.UserProfile != null)
            {
                _service.Commit();
                NavigationService.GoBack();
                return;
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            if (isEdit)
            {
                _user.Login = temp.Login;
                _user.Password = temp.Password;
                _user.Email = temp.Email;
                _user.Name = temp.Name;
                _user.Role = temp.Role;
            }

            NavigationService.GoBack();
        }
    }
}