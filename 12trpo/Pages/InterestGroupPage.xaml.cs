using _12trpo.Data;
using _12trpo.Service;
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
    /// Логика взаимодействия для InterestGroupPage.xaml
    /// </summary>
    public partial class InterestGroupPage : Page
    {
        public InterestGroupService service = new InterestGroupService();
        public InterestGroup group = new InterestGroup();
        public InterestGroup duplicate = new InterestGroup();

        bool isEdit = false;
        public InterestGroupPage(InterestGroup? group = null)
        {
            if (group != null)
            {
                isEdit = true;

                duplicate.UserInterestGroups = group.UserInterestGroups;
                duplicate.Id = group.Id;
                duplicate.Title = group.Title;
                duplicate.Description = group.Description;
                
                this.group = group;
            }
            else
            {
                isEdit = false;
                this.group = new InterestGroup();
            }
            DataContext = this.group;
            System.Diagnostics.Debug.WriteLine($"DataContext: {DataContext?.GetType().Name ?? "NULL"}");
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (isEdit)
                    service.Update(group);
                else
                    service.Add(group);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); 
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (isEdit)
            {
                group.UserInterestGroups = duplicate.UserInterestGroups;
                group.Id = duplicate.Id;
                group.Title = duplicate.Title;
                group.Description = duplicate.Description;
            }
            NavigationService.GoBack();
        }
    }
}
