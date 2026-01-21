using Shop.data;

namespace ManagerStoreApp_Proiect3_MIP;

public partial class LoginPage : ContentPage
{
    private readonly UserService _userService = new UserService();

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
       
        await _userService.RegisterAsync("admin", "admin", "Administrator", "Admin");

        var user = await _userService.LoginAsync(UsernameEntry.Text, PasswordEntry.Text);

        if (user != null)
        {
            Application.Current.MainPage = new NavigationPage(new MainPage(user.Role));

        }
        else
        {
            ErrorLabel.Text = "Username sau parola gresita!";
        }
    }
}