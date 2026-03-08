using _12trpo.Data;
using _12trpo.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace _12trpo.Service
{
    /// <summary>
    /// Логика взаимодействия для GroupsPage.xaml
    /// </summary>
    public partial class GroupsPage : Page
    {
        public InterestGroupService service { get; set; } = new InterestGroupService();
        public InterestGroup group { get; set; }

        public GroupsPage()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void btnAddGroup_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate( new InterestGroupPage()); 
           
        }

        private void btnDeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }
            if (MessageBox.Show("Удалить группу?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(group);
                service.GetAll();
                group = null;
            }
        }

        private void btnMembers_Click(object sender, RoutedEventArgs e)
        {
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }
            NavigationService.Navigate( new GroupMembersPage(group));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            service.GetAll();
        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (group == null)
            {
                MessageBox.Show("Выберите группу!");
                return;
            }
            NavigationService.Navigate( new InterestGroupPage(group));
                service.GetAll();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
