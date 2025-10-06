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

namespace exam
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new typfdbEntities())
            {
                var user = context.Users.FirstOrDefault(x => x.username == txtUsername.Text && x.password == txtPassword.Text);
                if (user != null)

                {
                    if (user.role == "admin")
                    {
                        MessageBox.Show("Вы вошли как администратор", "Успех");
                        var Window2 = new Usersdata();
                        Window2.Show();
                        this.Close();
                    }
                    else if (user.role == "user")
                    {
                        MessageBox.Show("Вы вошли как пользователь", "Успех");
                    }
                }
                else
                {
                    MessageBox.Show("Неопознанный пользователь", "Ошибка");
                }
            }
        }
    }
}

