using Shop.data;
using Shop.data.Models;
using Microsoft.EntityFrameworkCore;

namespace ManagerStoreApp_Proiect3_MIP;

public partial class CategoryPage : ContentPage
{
    Category categorieSelectata;
    string _rol;
    public CategoryPage(string rol)
    {
        InitializeComponent();
        Load();
        _rol = rol;
        AplicaRestrictii();
    }

    private void AplicaRestrictii()
    {
        if (_rol != "Admin" && _rol != "Administrator")
        {
            CategoryNameEntry.IsVisible = false;
            BtnAddCat.IsVisible = false;
            BtnUpdateCat.IsVisible = false;
            BtnDeleteCat.IsVisible = false;
        }
    }

    async void Load()
    {
        using var db = new ShopDbContext();
        CategoriesListView.ItemsSource = await db.Categories.ToListAsync();
    }

    private void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        categorieSelectata = e.SelectedItem as Category;
        if (categorieSelectata != null)
        {
            CategoryNameEntry.Text = categorieSelectata.Name;
        }
    }

    async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CategoryNameEntry.Text))
        {
            await DisplayAlert("Eroare", "Câmpul este gol!", "OK");
            return;
        }

        using var db = new ShopDbContext();
        db.Categories.Add(new Category { Name = CategoryNameEntry.Text });
        await db.SaveChangesAsync();

        CategoryNameEntry.Text = "";
        Load();
    }


    async void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        var cat = CategoriesListView.SelectedItem as Category;
        if (cat == null) return;

        using var db = new ShopDbContext();
        db.Categories.Remove(cat);
        await db.SaveChangesAsync();

        Load();
    }

    async void OnUpdateCategoryClicked(object sender, EventArgs e)
    {
        if (categorieSelectata == null)
        {
            await DisplayAlert("Eroare", "Selectează o categorie!", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(CategoryNameEntry.Text)) return;

        using var db = new ShopDbContext();
        var cat = await db.Categories.FindAsync(categorieSelectata.Id);
        if (cat == null) return;

        cat.Name = CategoryNameEntry.Text;
        await db.SaveChangesAsync();

        await DisplayAlert("Succes", "Categoria a fost actualizată!", "OK");

        CategoryNameEntry.Text = "";
        categorieSelectata = null;
        Load();
    }

}
