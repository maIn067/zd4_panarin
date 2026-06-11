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
    public partial class MainTabbedPage : TabbedPage
    {
        public MainTabbedPage(string lastName)
        {
            InitializeComponent();
            CurrencyPage currencyPage = this.Children[1] as CurrencyPage;
            if (currencyPage != null)
            {
                currencyPage.SetUserLastName(lastName);
            }
        }
    }
}