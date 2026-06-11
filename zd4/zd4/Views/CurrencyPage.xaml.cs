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
    public partial class CurrencyPage : ContentPage
    {
        public CurrencyPage()
        {
            InitializeComponent();
            DatePickerControl.Date = DateTime.Today;
            UpdateDateLabel(DateTime.Today);
        }

        public void SetUserLastName(string lastName)
        {
            if (!string.IsNullOrEmpty(lastName))
            {
                WelcomeUserLabel.Text = $"Добро пожаловать, {lastName}!";
                WelcomeUserLabel.IsVisible = true;
            }
        }

        private void OnDateSelected(object sender, DateChangedEventArgs e)
        {
            UpdateDateLabel(e.NewDate);
        }

        private void UpdateDateLabel(DateTime date)
        {
            SelectedDateLabel.Text = $"Текущая дата: {date:dd/MM/yyyy}";
        }
    }
}