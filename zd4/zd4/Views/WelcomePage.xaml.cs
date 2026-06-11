using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd4.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
            SignInButton.Clicked += OnSignInClicked;

            //Загружаем сохранённые данные
            if (Application.Current.Properties.ContainsKey("SavedLastName"))
            {
                LastNameEntry.Text = Application.Current.Properties["SavedLastName"]?.ToString();
                RememberCheckBox.IsChecked = true;
            }
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            //Проверка на заполнение полей
            if (string.IsNullOrWhiteSpace(LastNameEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите фамилию", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите пароль", "OK");
                return;
            }

            if (PasswordEntry.Text.Length < 3)
            {
                await DisplayAlert("Ошибка", "Пароль должен быть не менее 3 символов", "OK");
                return;
            }

            if (RememberCheckBox.IsChecked)
            {
                Application.Current.Properties["SavedLastName"] = LastNameEntry.Text;
                await Application.Current.SavePropertiesAsync();
            }
            else
            {
                if (Application.Current.Properties.ContainsKey("SavedLastName"))
                {
                    Application.Current.Properties.Remove("SavedLastName");
                    await Application.Current.SavePropertiesAsync();
                }
            }

            string lastName = LastNameEntry.Text.Trim();
            var mainPage = new MainTabbedPage(lastName);
            Application.Current.MainPage = new NavigationPage(mainPage);
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Восстановление пароля", "Обратитесь к администратору", "OK");
        }
    }
}