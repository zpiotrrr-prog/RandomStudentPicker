namespace RandomStudentPicker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            var navPage = new NavigationPage(new MainPage());
            navPage.BarBackgroundColor = Color.FromArgb("#0E7490"); // Ciemny turkus/morski
            navPage.BarTextColor = Color.FromArgb("#115E59"); // Ciemna zieleń, aby tekst był widoczny

            MainPage = navPage;
        }
    }
}
