using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
using System.Windows.Shapes;

namespace exam
{
    /// <summary>
    /// Interaction logic for ChangeUsersData.xaml
    /// </summary>
    public partial class ChangeUsersData : Window
    {
        private Users user = new Users();


        public ChangeUsersData(Users selectedUser)
        {
            InitializeComponent();
            this.DataContext = selectedUser;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new typfdbEntities())
            {
                user = this.DataContext as Users;
                context.Users.AddOrUpdate(user);
                context.SaveChanges();
                var window = new Usersdata();
                window.Show();
                this.Close();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var window = new Usersdata();
            window.Show();
            this.Close();
        }
    }
}
