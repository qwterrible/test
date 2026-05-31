using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using test.Classes;


namespace test.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnSign(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TxbLogin.Text == "")
                {
                    MessageBox.Show("Введите логин", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (TxbPassword.Text == "")
                {
                    MessageBox.Show("Введите пароль", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка на блокировку
                var user = AppData.db.Users.FirstOrDefault
                    (u => u.Login == TxbLogin.Text);

                if (user != null && user.Is_Blocked == true)
                {
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var CurrentUser = AppData.db.Users.FirstOrDefault
                    (u => u.Login == TxbLogin.Text && u.Password == TxbPassword.Text);

                if (CurrentUser == null)
                {
                    // Считаем попытки в БД
                    if (user != null)
                    {
                        user.Attempts = (user.Attempts ?? 0) + 1;
                        if (user.Attempts >= 3)
                        {
                            user.Is_Blocked = true;
                            AppData.db.SaveChanges();
                            MessageBox.Show("Вы заблокированы. Обратитесь к администратору.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        else
                        {
                            AppData.db.SaveChanges();
                            MessageBox.Show("Вы ввели неверный логин или пароль.\nПожалуйста, проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Вы ввели неверный логин или пароль.\nПожалуйста, проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Сброс попыток при успешном входе
                    CurrentUser.Attempts = 0;
                    AppData.db.SaveChanges();

                    switch (CurrentUser.RoleID)
                    {
                        case 1:
                            NavigationService.Navigate(new AdminPage());
                            MessageBox.Show("Вы успешно авторизовались");
                            break;
                        case 2:
                            NavigationService.Navigate(new UserPage());
                            MessageBox.Show("Вы успешно авторизовались");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}



