using Shop.data;
using Shop.data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Layouts;

namespace ManagerStoreApp_Proiect3_MIP;

public partial class ProductPage : ContentPage
{
    Product produsSelectat;
    string rolUtilizator;
    public ProductPage(string rol)
    {
        InitializeComponent();
        rolUtilizator = rol;
        AplicaRestrictii();
    }

    private async void OnProductSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string textCautat = e.NewTextValue;

        using var db = new ShopDbContext();

        var listaProduse = await db.Products.ToListAsync();
        var listaCategorii = await db.Categories.ToListAsync();

        foreach (var prod in listaProduse)
        {
            foreach (var cat in listaCategorii)
            {
                if (prod.CategoryId == cat.Id)
                {
                    prod.Category = cat;
                    break;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(textCautat))
        {
            ProductsListView.ItemsSource = listaProduse;
            return;
        }

        var rezultate = new List<Product>();
        foreach (var prod in listaProduse)
        {
            if (prod.Name.ToLower().Contains(textCautat.ToLower()))
            {
                rezultate.Add(prod);
            }
        }

        ProductsListView.ItemsSource = rezultate;
    }


    private void AplicaRestrictii()
    {
        if (rolUtilizator != "Admin" && rolUtilizator != "Administrator")
        {
            BtnAdd.IsVisible = false;
            BtnUpdate.IsVisible = false;
            BtnDelete.IsVisible = false;

            ProdNameEntry.IsVisible = false;
            ProdPriceEntry.IsVisible = false;
            ProdStockEntry.IsVisible = false;
            CategoryPicker.IsVisible = false;
            CatLabel.IsVisible = false;
            
        }
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Load();
    }

    private async void OnFilterCategoryChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        if (picker.SelectedIndex < 0) return;

        string selectie = picker.Items[picker.SelectedIndex];

        using var db = new ShopDbContext();
        var query = db.Products.Include(p => p.Category).AsQueryable();

        if (selectie != "Toate")
        {
            query = query.Where(p => p.Category.Name == selectie);
        }

        ProductsListView.ItemsSource = await query.ToListAsync();
    }
    async void Load()
    {
        using var db = new ShopDbContext();
        var categorii = await db.Categories.ToListAsync();
        var listaProduse = await db.Products.Include(p => p.Category).ToListAsync();
        ProductsListView.ItemsSource = listaProduse;
        foreach (var cat in categorii)
        {
            if (!FilterCategoryPicker.Items.Contains(cat.Name))
            {
                FilterCategoryPicker.Items.Add(cat.Name);
            }
        }

        CategoryPicker.ItemsSource = categorii;
    }

    void OnProductSelected(object sender, SelectedItemChangedEventArgs e)
    {
        produsSelectat = e.SelectedItem as Product;
        if (produsSelectat == null) return;

        ProdNameEntry.Text = produsSelectat.Name;
        ProdPriceEntry.Text = produsSelectat.Price.ToString();
        ProdStockEntry.Text = produsSelectat.Stock.ToString();

        CategoryPicker.SelectedItem = null;
        var categorii = CategoryPicker.ItemsSource as List<Category>;
        if (categorii != null)
        {
            for (int i = 0; i < categorii.Count; i++)
            {
                if (categorii[i].Id == produsSelectat.CategoryId)
                {
                    CategoryPicker.SelectedItem = categorii[i];
                    break;
                }
            }
        }
    }

    async void OnAddClicked(object sender, EventArgs e)
    {
       
        if (string.IsNullOrWhiteSpace(ProdNameEntry.Text))
        {
            await DisplayAlert("Eroare", "Numele produsului este obligatoriu!", "OK");
            return;
        }

        var cat = CategoryPicker.SelectedItem as Category;
        if (cat == null)
        {
            await DisplayAlert("Eroare", "Selectați o categorie!", "OK");
            return;
        }

        using var db = new ShopDbContext();

        bool existaDeja = await db.Products.AnyAsync(p => p.Name.ToLower() == ProdNameEntry.Text.ToLower());
        if (existaDeja)
        {
            await DisplayAlert("Eroare", "Acest produs există deja în bază!", "OK");
            return;
        }

        if (!decimal.TryParse(ProdPriceEntry.Text, out decimal pret) || pret <= 0)
        {
            await DisplayAlert("Eroare", "Prețul trebuie să fie un număr mai mare decât 0!", "OK");
            return;
        }

        if (!int.TryParse(ProdStockEntry.Text, out int stoc) || stoc < 0)
        {
            await DisplayAlert("Eroare", "Stocul trebuie să fie un număr pozitiv!", "OK");
            return;
        }

        var p = new Product
        {
            Name = ProdNameEntry.Text,
            Price = pret,
            Stock = stoc,
            CategoryId = cat.Id
        };

        db.Products.Add(p);
        await db.SaveChangesAsync();

        ProdNameEntry.Text = "";
        ProdPriceEntry.Text = "";
        ProdStockEntry.Text = "";
        CategoryPicker.SelectedItem = null;

        Load();
        
    }

    async void OnUpdateClicked(object sender, EventArgs e)
    {
        if (produsSelectat == null) return;
        var cat = CategoryPicker.SelectedItem as Category;
        if (cat == null) return;

        using var db = new ShopDbContext();
        var p = await db.Products.FindAsync(produsSelectat.Id);
        if (p == null) return;

        p.Name = ProdNameEntry.Text;
        p.Price = decimal.Parse(ProdPriceEntry.Text);
        p.Stock = int.Parse(ProdStockEntry.Text);
        p.CategoryId = cat.Id;

        await db.SaveChangesAsync();
        await DisplayAlert("Succes", "Produs actualizat!", "OK");
        Load();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (produsSelectat == null) return;

        using var db = new ShopDbContext();
        db.Products.Remove(produsSelectat);
        await db.SaveChangesAsync();
        Load();
    }
}
