using Xamarin.Forms;
using FRPetDigital.Core.Views;

namespace FRPetDigital.Core
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new PaginaCapturaPedido());
        }
    }
}
