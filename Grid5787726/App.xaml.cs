using Microsoft.Extensions.DependencyInjection;

namespace Grid5787726
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploGrid();
        }
    }
}