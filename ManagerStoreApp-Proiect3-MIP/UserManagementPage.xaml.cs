using Shop.data;
using Shop.data.Models;
using System.Text.RegularExpressions;

namespace ManagerStoreApp_Proiect3_MIP;

public partial class UserManagementPage : ContentPage
{
    UserService userService = new UserService();
    User utilizatorSelectat;

    public UserManagementPage()
    {
        InitializeComponent();
        LoadUsers();
    }

    private async void LoadUsers()
    {
        var listaNoua = await userService.GetAllUsersAsync();
        UsersListView.ItemsSource = null;
        UsersListView.ItemsSource = listaNoua;
    }

    private bool EsteParolaValida(string parola)
    {
        var regex = new Regex(@"^(?=.*[A-Z])(?=.*[!@#$%^&*(),.??""':{}|<>])(?=.{8,})");
        return regex.IsMatch(parola);
    }

    private async void OnUserSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string textCautat = e.NewTextValue;
        if (string.IsNullOrWhiteSpace(textCautat))
        {
            LoadUsers();
            return;
        }

        var listaCompleta = await userService.GetAllUsersAsync();
        var listaFiltrata = new List<User>();

        foreach (var u in listaCompleta)
        {
            if (u.Username.ToLower().Contains(textCautat.ToLower()))
            {
                listaFiltrata.Add(u);
            }
        }

        UsersListView.ItemsSource = listaFiltrata;
    }


    async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UserEntry.Text) ||
        string.IsNullOrWhiteSpace(PassEntry.Text) ||
        RolePicker.SelectedIndex == -1)
        {
            await DisplayAlert("Eroare", "Toate câmpurile sunt obligatorii!", "OK");
            return;
        }

        var listaUtilizatori = await userService.GetAllUsersAsync();
        bool existaDeja = listaUtilizatori.Any(u => u.Username.ToLower() == UserEntry.Text.ToLower());

        if (existaDeja)
        {
            await DisplayAlert("Eroare", "Acest nume de utilizator este deja folosit!", "OK");
            return;
        }

        string parola = PassEntry.Text;
        var regex = new System.Text.RegularExpressions.Regex(@"^(?=.*[A-Z])(?=.*[!@#$%^&*(),.??""':{}|<>])(?=.{8,})");

        if (!regex.IsMatch(parola))
        {
            await DisplayAlert("Parolă Slabă",
                "Parola trebuie să conțină minim 8 caractere, o literă mare și un caracter special!",
                "OK");
            return;
        }

        await userService.RegisterAsync(UserEntry.Text, PassEntry.Text, UserEntry.Text, RolePicker.SelectedItem.ToString());

        UserEntry.Text = "";
        PassEntry.Text = "";

        LoadUsers();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        User user = UsersListView.SelectedItem as User;
        if (user == null) return;

        await userService.DeleteUserAsync(user.Id);
        LoadUsers();
    }
    private void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        utilizatorSelectat = e.SelectedItem as User;
        if (utilizatorSelectat != null)
        {
            UserEntry.Text = utilizatorSelectat.Username;
            RolePicker.SelectedItem = utilizatorSelectat.Role;
        }
    }

    async void OnUpdateClicked(object sender, EventArgs e)
    {
        
        if (utilizatorSelectat == null)
        {
            await DisplayAlert("Eroare", "Selectează un user!", "OK");
            return;
        }

        if (RolePicker.SelectedItem == null)
        {
            await DisplayAlert("Atenție", "Te rugăm să alegi un rol (Admin sau Simplu)!", "OK");
            return;
        }

        string parola = PassEntry.Text;
        var regex = new System.Text.RegularExpressions.Regex(@"^(?=.*[A-Z])(?=.*[!@#$%^&*(),.??""':{}|<>])(?=.{8,})");

        if (PassEntry.Text != null)
        {
            if (!regex.IsMatch(parola))
            {
                await DisplayAlert("Parolă Slabă",
                    "Parola trebuie să conțină minim 8 caractere, o literă mare și un caracter special!",
                    "OK");
                return;
            }

        }

        await userService.UpdateUserAsync(
            utilizatorSelectat.Id,
            UserEntry.Text,
            PassEntry.Text,
            RolePicker.SelectedItem.ToString()
        );

        await DisplayAlert("Succes", "User actualizat!", "OK");
        LoadUsers();
    }

}
