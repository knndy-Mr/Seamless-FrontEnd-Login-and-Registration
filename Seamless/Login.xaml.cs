namespace Seamless
{
    public partial class Login : ContentPage
    {
        public Login()
        {
            InitializeComponent();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

     
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // Note: Make sure your Entry controls in Login.xaml are named
            // "UsernameEntry" and "PasswordEntry" for this to work.
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;

            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
            {
          
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await DisplayAlert("Error", "Please enter a username and password.", "OK");
            }
        }
    }
}