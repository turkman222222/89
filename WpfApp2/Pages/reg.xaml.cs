using System;
using System.Windows;
using System.Windows.Controls;

using WpfApp2.ApplicatinData;
using static System.Data.Entity.Infrastructure.Design.Executor;

namespace WpfApp2.Pages
{
    public partial class reg : Page
    {
        public reg()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Users userObjj = new Users()
                {
                    
                    Email = Email_txt.Text,
                    FirstName = FirstName_txt.Text,
                    LastName = LastName_txt.Text,
                    Username = Username_txt.Text,
                    Phone = phone_txt.Text,
                    password = Password_box.Password,
                    RoleID = 3
                };

                ApplicatinData.AppConnect.baseModel.Users.Add(userObjj);
                ApplicatinData.AppConnect.baseModel.SaveChanges();

                MessageBox.Show("Успешно зарегистрирован!");

                // Очистка полей
                Username_txt.Text = "";
                Email_txt.Text = "";
                FirstName_txt.Text = "";
                LastName_txt.Text = "";
                phone_txt.Text = "";
                Password_box.Password = "";
            }
            catch
            {
                MessageBox.Show("Ошибка регистрации!");
            }
        }
    }
}