using _12trpo.Data;
using _12trpo.Service;
using System.Collections.ObjectModel;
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
        public User _user { get; set; } = new();
        private bool isEdit = false;
        private bool isNew = false;
        private UserProfile temp = new UserProfile();
        public ObservableCollection<UserInterestGroup> UserGroups { get; set; } = new();
        public UserInterestGroupService uigService { get; set; } = new();
        public Profile(User? _editProfile = null, bool? isNew = false)
        {
            InitializeComponent();
            if (isNew == true)
            {
                _user = Manager._user;
            }
            if (_editProfile != null)
            {
                _user = _editProfile;
                isEdit = true;
            }
            DataContext = _user.UserProfile;
            if (_user.UserProfile != null)
            {
                temp.AvatarUrl = _user.UserProfile.AvatarUrl;
                temp.Phone = _user.UserProfile.Phone;
                temp.Birthday = _user.UserProfile.Birthday;
                temp.Bio = _user.UserProfile.Bio;
            }
            else
            {
                _user.UserProfile = new UserProfile();
            }
            GroupsPanel.DataContext = this;
            uigService.GetUserGroups(_user.Id);
        }


        private void save(object sender, RoutedEventArgs e)
        {
            if (_user.UserProfile.AvatarUrl == "" )
            {
                MessageBox.Show("Заполните фото профиля");
                return;
            }
            if (_user.UserProfile == null)
            {
                _service.Add(_user);
            }
            else if (_user.UserProfile != null)
            {
                _service.Commit();
            }

            NavigationService.Navigate(new MainPage());
        }

        private void back(object sender, RoutedEventArgs e)
        {
            if (isNew)
            {
                _user.UserProfile = null;
            }
            else if (isEdit)
            {
                _user.UserProfile.AvatarUrl = temp.AvatarUrl;
                _user.UserProfile.Phone = temp.Phone;
                _user.UserProfile.Birthday = temp.Birthday;
                _user.UserProfile.Bio = temp.Bio;
                
            }


                NavigationService.GoBack();
        }

    }
}
