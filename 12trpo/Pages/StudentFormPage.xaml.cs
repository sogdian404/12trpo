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
                _user = _editStudent;
                isEdit = true;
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
           
            if (_user.Login == "" || _user.Password == "" || _user.Email == "" || _user.Name == "")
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
          
            if (isEdit)
            {
                _service.Commit();
            }
            else
                _service.Add(_user);
            NavigationService.GoBack();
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