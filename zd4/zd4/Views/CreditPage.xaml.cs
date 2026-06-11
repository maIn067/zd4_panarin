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
            //Меняем цвет ползунка
            RateSlider.ThumbColor = Color.Blue;
            RateSlider.MinimumTrackColor = Color.Blue;
            RateSlider.MaximumTrackColor = Color.LightBlue;
            //Подписываемся на событие изменения значения слайдера
            RateSlider.ValueChanged += (s, e) =>
            {
                RateValueLabel.Text = e.NewValue.ToString("F1") + "%";
                CalculateCredit();
            };
            //Подписываемся на изменение текста в поле Сумма
            SumEntry.TextChanged += (s, e) => CalculateCredit();
            //Подписываемся на изменение текста в поле Срок
            MonthsEntry.TextChanged += (s, e) => CalculateCredit();
        }
        //Метод расчета кредита
        private void CalculateCredit()
        {
            //Проверка ввода суммы кредита
            if (!double.TryParse(SumEntry.Text, out double sum) || sum <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: —";
                TotalAmountLabel.Text = "Общая сумма: —";
                OverpaymentLabel.Text = "Переплата: —";
                return;
            }
            //Проверка ввода срока кредита
            if (!int.TryParse(MonthsEntry.Text, out int months) || months <= 0)
            {
                MonthlyPaymentLabel.Text = "Ежемесячный платеж: —";
                TotalAmountLabel.Text = "Общая сумма: —";
                OverpaymentLabel.Text = "Переплата: —";
                return;
            }
            //Получаем процентную ставку и переводим в доли
            double rate = RateSlider.Value / 100;
            double annuityPayment;
            double totalAmount;
            double overpayment;
            //Расчет для ставки 0%
            if (rate == 0)
            {
                annuityPayment = sum / months;
                totalAmount = sum;
                overpayment = 0;
            }
            //Расчет аннуитетного платежа
            else
            {
                double monthlyRate = rate / 12;
                annuityPayment = sum * monthlyRate * Math.Pow(1 + monthlyRate, months) / (Math.Pow(1 + monthlyRate, months) - 1);
                totalAmount = annuityPayment * months;
                overpayment = totalAmount - sum;
            }
            //Выводим результаты
            MonthlyPaymentLabel.Text = $"Ежемесячный платеж: {annuityPayment:F2} ₽";
            TotalAmountLabel.Text = $"Общая сумма: {totalAmount:F2} ₽";
            OverpaymentLabel.Text = $"Переплата: {overpayment:F2} ₽";
        }
    }
}