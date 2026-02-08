using _12trpo.Data;
using _12trpo.Service;
using _12trpo.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _12trpo.Pages
{
    /// <summary>
    /// Логика взаимодействия для Profile.xaml
    /// </summary>
    public partial class Profile : Page
    {
        private UsersService _service = new();
        public User _user = new();
        private bool isEdit = false;
        private UserProfile temp = new UserProfile();
        public Profile(User? _editProfile = null)
        {
            
            InitializeComponent();
            if (_editProfile != null)
            {
                _user.UserProfile = _editProfile.UserProfile;
                isEdit = true;
            }
            if (_user.UserProfile == null)
                _user.UserProfile = new UserProfile();
            DataContext = _user.UserProfile;
            temp.AvatarUrl = _user.UserProfile.AvatarUrl;
            temp.Phone = _user.UserProfile.Phone;
            temp.Birthday = _user.UserProfile.Birthday;
            temp.Bio = _user.UserProfile.Bio;
        }
        
       

        private void save(object sender, RoutedEventArgs e)
        {

            if (_user.UserProfile.AvatarUrl == "" || _user.UserProfile.Phone == "" || _user.UserProfile.Bio == "")
            {
                MessageBox.Show("Заполните все поля корректно");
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
                _user.UserProfile.AvatarUrl = temp.AvatarUrl;
                _user.UserProfile.Phone = temp.Phone;
                _user.UserProfile.Birthday = temp.Birthday;
                _user.UserProfile.Bio = temp.Bio;
            }

            NavigationService.GoBack();
        }

        private void Image_GiveFeedback(object sender, GiveFeedbackEventArgs e)
        {

        }
    }
}
