using _12trpo.Data;
using _12trpo.Service;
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
        public User _student = new();
        private bool isEdit = false;

        public StudentFormPage(User? _editStudent = null)
        {
            InitializeComponent();
            if (_editStudent != null)
            {
                _student = _editStudent;
                isEdit = true;
            }
            DataContext = _student;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (isEdit)
                _service.Commit();
            else
                _service.Add(_student);
            NavigationService.GoBack();
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}