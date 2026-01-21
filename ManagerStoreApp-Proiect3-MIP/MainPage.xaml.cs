namespace ManagerStoreApp_Proiect3_MIP;

public partial class MainPage : ContentPage
{
    string rolUt;
    public MainPage(string rol)
    {
        InitializeComponent();
        rolUt= rol;
        AdminButton.IsVisible = (rol == "Admin" || rol == "Administrator");
    }

    async void OnAdminClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new UserManagementPage());
    }

    void OnLogoutClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage =
            new NavigationPage(new LoginPage());
    }

    private async void OnCategoriesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CategoryPage(rolUt));
    }

    private async void OnProductsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage(rolUt));
    }
}
