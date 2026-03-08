using _12trpo.Data;
using _12trpo.Service;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace _12trpo.Pages
{
    public partial class GroupMembersPage : Page
    {
        public UserInterestGroupService service { get; set; } = new();
        public UsersService usersService { get; set; } = new();
        private InterestGroup _group;
        public User SelectedUser { get; set; }
        public UserInterestGroup SelectedMember { get; set; }

        public GroupMembersPage(InterestGroup group)
        {
            InitializeComponent();
            
            _group = group;
            service.GetGroupMembers(_group.Id);
            _group = group;
            DataContext = this;
        }
        
        private void btnAddMember_Click(object sender, RoutedEventArgs e)
        {
            if (cbUsers.SelectedItem is User selectedUser)
            {
                var record = service.Members.FirstOrDefault(uig => uig.UserId == selectedUser.Id && uig.InterestGroupId == _group.Id);
                if (record != null)
                {
                    MessageBox.Show("Пользователь уже добавлен в эту группу!");
                    return;
                }

                bool isModerator = (cbRole.SelectedItem as ComboBoxItem)?.Content.ToString() == "Модератор";
                var joinedAt = dpJoinedAt.SelectedDate ?? DateTime.Now;
                service.AddUserToGroup(selectedUser.Id, _group.Id, joinedAt, isModerator);
                service.GetGroupMembers(_group.Id);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (lvMembers.SelectedItem is UserInterestGroup selected)
            {
                service.RemoveUserFromGroup(selected.UserId, selected.InterestGroupId);
                service.GetGroupMembers(_group.Id);
            }
        }
        private void Button_back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
