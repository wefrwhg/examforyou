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
using System.Windows.Shapes;

namespace exam
{
    /// <summary>
    /// Interaction logic for Usersdata.xaml
    /// </summary>
    public partial class Usersdata : Window
    {
        public Usersdata()
        {
            InitializeComponent();
            using (var context = new typfdbEntities())
            {
                userlist.ItemsSource = context.Users.ToList();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (userlist.SelectedItem is Users selectedUser)
            {
                using (var context = new typfdbEntities())
                {
                    var userToDelete = context.Users.FirstOrDefault(x => x.id == selectedUser.id);
                    context.Users.Remove(userToDelete);
                    context.SaveChanges();
                    userlist.ItemsSource = context.Users.ToList();
                }
            }
            else
            {
                MessageBox.Show("Пользователь не выбран!");
            }
        }


        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var window = new AddUserWindow();
            window.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (userlist.SelectedItem is Users selectedUser)
            {
                var window = new ChangeUsersData(selectedUser);
                window.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь не выбран!");
            }
        }
    }
}
