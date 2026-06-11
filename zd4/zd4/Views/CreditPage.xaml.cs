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
    public partial class CreditPage : ContentPage
    {
        public CreditPage()
        {
            InitializeComponent();
            //Цвет слайдера
            RateSlider.ThumbColor = Color.Blue;
            RateSlider.MinimumTrackColor = Color.Blue;
            RateSlider.MaximumTrackColor = Color.LightBlue;

            RateSlider.ValueChanged += (s, e) =>
            {
                RateValueLabel.Text = e.NewValue.ToString("F1") + "%";
                CalculateCredit();
            };
            SumEntry.TextChanged += (s, e) => CalculateCredit();
            MonthsEntry.TextChanged += (s, e) => CalculateCredit();
        }

        private void CalculateCredit()
        {
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0 ||
                !int.TryParse(MonthsEntry.Text, out int months) || months <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: —";
                TotalAmountLabel.Text = "Общая сумма: —";
                OverpaymentLabel.Text = "Переплата: —";
                return;
            }

            double rate = RateSlider.Value / 100;
            double annuityPayment, totalAmount, overpayment;

            if (rate == 0)
            {
                annuityPayment = sum / months;
                totalAmount = sum;
                overpayment = 0;
            }
            else
            {
                double monthlyRate = rate / 12;
                annuityPayment = sum * monthlyRate * Math.Pow(1 + monthlyRate, months) / (Math.Pow(1 + monthlyRate, months) - 1);
                totalAmount = annuityPayment * months;
                overpayment = totalAmount - sum;
            }

            MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {annuityPayment:F2} ₽";
            TotalAmountLabel.Text = $"Общая сумма: {totalAmount:F2} ₽";
            OverpaymentLabel.Text = $"Переплата: {overpayment:F2} ₽";
        }
    }
}