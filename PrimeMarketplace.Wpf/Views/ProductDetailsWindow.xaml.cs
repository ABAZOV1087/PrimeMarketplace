using System.Windows;
using System.Windows.Controls;
using PrimeMarketplace.Wpf.Models;
using PrimeMarketplace.Wpf.Services;

namespace PrimeMarketplace.Wpf.Views;

public partial class ProductDetailsWindow : Window
{
    private readonly ProductItem _product;

    public ProductDetailsWindow(ProductItem product)
    {
        InitializeComponent();
        _product = product;
        TitleText.Text = $"{product.Name} — {product.Price} ₽";
        MetaText.Text = $"Категория: {product.CategoryName} | Рейтинг: {product.AverageRating} | Остаток: {product.StockQuantity} шт. (в уп.: {product.PackQuantity})";
        DescText.Text = product.Description;
        AddReviewPanel.Visibility = ApiClientService.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        Loaded += async (_, _) => await LoadReviewsAsync();
    }

    private async Task LoadReviewsAsync()
    {
        ReviewsList.ItemsSource = await ApiClientService.GetReviewsAsync(_product.Id);
    }

    private async void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAuthorized) { MessageBox.Show("Сначала авторизуйтесь"); return; }
        var res = await ApiClientService.AddToCartAsync(_product.Id, 1);
        MessageBox.Show(res.Message);
    }

    private async void AddFav_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAuthorized) { MessageBox.Show("Сначала авторизуйтесь"); return; }
        var res = await ApiClientService.AddToFavoritesAsync(_product.Id);
        MessageBox.Show(res.Message);
    }

    private async void BuyNow_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAuthorized) { MessageBox.Show("Сначала авторизуйтесь"); return; }
        var points = await ApiClientService.GetPickupPointsAsync();
        if (points.Count == 0) { MessageBox.Show("Нет доступных ПВЗ"); return; }

        var res = await ApiClientService.CreateOrderAsync(0, null, points[0].Id, _product.Id, 1);
        MessageBox.Show(res.Message);
    }

    private async void SendReview_Click(object sender, RoutedEventArgs e)
    {
        int rating = RatingCombo.SelectedIndex + 1;
        var res = await ApiClientService.AddReviewAsync(_product.Id, rating, CommentBox.Text);
        MessageBox.Show(res.Message);
        if (res.Ok)
        {
            CommentBox.Clear();
            await LoadReviewsAsync();
        }
    }

    private async void DeleteReview_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAdmin) { MessageBox.Show("Доступно только администратору"); return; }
        if (sender is Button btn && btn.Tag is int id)
        {
            await ApiClientService.DeleteReviewAsync(id);
            await LoadReviewsAsync();
        }
    }
}

