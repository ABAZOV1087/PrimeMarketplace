using System.Windows;
using System.Windows.Controls;
using PrimeMarketplace.Wpf.Models;
using PrimeMarketplace.Wpf.Services;
using PrimeMarketplace.Wpf.Views;

namespace PrimeMarketplace.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            OpenAuthDialog();
            await RefreshAllAsync();
        };
    }

    private void OpenAuthDialog()
    {
        var auth = new AuthWindow();
        auth.ShowDialog();
        UpdateRoleUi();
    }

    private void UpdateRoleUi()
    {
        UserStatusText.Text = $"{ApiClientService.CurrentLogin} ({ApiClientService.CurrentRole})";
        CartTab.Visibility = ApiClientService.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        FavoritesTab.Visibility = ApiClientService.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        OrdersTab.Visibility = ApiClientService.IsAuthorized ? Visibility.Visible : Visibility.Collapsed;
        AdminTab.Visibility = ApiClientService.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        MainTabs.SelectedIndex = 0;
    }

    private async Task RefreshAllAsync()
    {
        var cats = await ApiClientService.GetCategoriesAsync();
        var filterCats = new List<CategoryItem> { new() { Id = 0, Name = "Все категории" } };
        filterCats.AddRange(cats);
        CategoryFilterCombo.ItemsSource = filterCats;
        CategoryFilterCombo.SelectedIndex = 0;
        AdmProdCat.ItemsSource = cats;
        if (cats.Count > 0) AdmProdCat.SelectedIndex = 0;

        PickupPointCombo.ItemsSource = await ApiClientService.GetPickupPointsAsync();
        if (PickupPointCombo.Items.Count > 0) PickupPointCombo.SelectedIndex = 0;

        await LoadCatalogAsync();
    }

    private async Task LoadCatalogAsync()
    {
        int? catId = (CategoryFilterCombo.SelectedItem as CategoryItem)?.Id;
        decimal? minP = decimal.TryParse(MinPriceBox.Text, out var min) ? min : null;
        decimal? maxP = decimal.TryParse(MaxPriceBox.Text, out var max) ? max : null;

        ProductsGrid.ItemsSource = await ApiClientService.GetProductsAsync(SearchBox.Text, catId, minP, maxP);
    }

    private async void SwitchAccount_Click(object sender, RoutedEventArgs e)
    {
        OpenAuthDialog();
        await RefreshAllAsync();
    }

    private async void FilterCatalog_Click(object sender, RoutedEventArgs e) => await LoadCatalogAsync();

    private void OpenDetails_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            new ProductDetailsWindow(p) { Owner = this }.ShowDialog();
        }
    }

    private async void QuickCart_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAuthorized) { MessageBox.Show("Войдите в аккаунт"); return; }
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            var res = await ApiClientService.AddToCartAsync(p.Id, 1);
            MessageBox.Show(res.Message);
        }
    }

    private async void QuickFav_Click(object sender, RoutedEventArgs e)
    {
        if (!ApiClientService.IsAuthorized) { MessageBox.Show("Войдите в аккаунт"); return; }
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            var res = await ApiClientService.AddToFavoritesAsync(p.Id);
            MessageBox.Show(res.Message);
        }
    }

    private async void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != MainTabs) return;
        if (MainTabs.SelectedItem == CartTab && ApiClientService.IsAuthorized) await LoadCartAsync();
        if (MainTabs.SelectedItem == FavoritesTab && ApiClientService.IsAuthorized) FavoritesGrid.ItemsSource = await ApiClientService.GetFavoritesAsync();
        if (MainTabs.SelectedItem == OrdersTab && ApiClientService.IsAuthorized) await LoadMyOrdersAsync();
        if (MainTabs.SelectedItem == AdminTab && ApiClientService.IsAdmin) await LoadAdminDataAsync();
    }

    private async Task LoadCartAsync()
    {
        var cart = await ApiClientService.GetCartAsync();
        CartGrid.ItemsSource = cart.Items;
        CartTotalText.Text = $"Итого: {cart.TotalCartPrice} ₽";
    }

    private async void PlusCart_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is CartLineItem item)
        {
            var res = await ApiClientService.UpdateCartQuantityAsync(item.ProductId, item.Quantity + 1);
            if (!res.Ok) MessageBox.Show(res.Message);
            await LoadCartAsync();
        }
    }

    private async void MinusCart_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is CartLineItem item)
        {
            await ApiClientService.UpdateCartQuantityAsync(item.ProductId, item.Quantity - 1);
            await LoadCartAsync();
        }
    }

    private async void RemoveCart_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is CartLineItem item)
        {
            await ApiClientService.RemoveFromCartAsync(item.ProductId);
            await LoadCartAsync();
        }
    }

    private async void Checkout_Click(object sender, RoutedEventArgs e)
    {
        int deliveryType = DeliveryTypeCombo.SelectedIndex;
        int? pvzId = (PickupPointCombo.SelectedItem as PickupPointItem)?.Id;
        var res = await ApiClientService.CreateOrderAsync(deliveryType, DeliveryAddressBox.Text, pvzId);
        MessageBox.Show(res.Message);
        if (res.Ok)
        {
            await LoadCartAsync();
            await LoadCatalogAsync();
        }
    }

    private async void MoveFavToCart_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            var res = await ApiClientService.MoveFavoriteToCartAsync(p.Id);
            MessageBox.Show(res.Message);
            FavoritesGrid.ItemsSource = await ApiClientService.GetFavoritesAsync();
        }
    }

    private async void RemoveFav_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            await ApiClientService.RemoveFromFavoritesAsync(p.Id);
            FavoritesGrid.ItemsSource = await ApiClientService.GetFavoritesAsync();
        }
    }

    private async Task LoadMyOrdersAsync()
    {
        bool asc = OrderSortCombo.SelectedIndex == 1;
        MyOrdersGrid.ItemsSource = await ApiClientService.GetMyOrdersAsync(asc);
    }

    private async void OrderSortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded && ApiClientService.IsAuthorized) await LoadMyOrdersAsync();
    }

    private void ShowOrderDetails_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is OrderItemData order)
        {
            var lines = order.Items.Select(i => $"{i.ProductName} x{i.Quantity} — {i.UnitPriceAtPurchase} ₽ (итого {i.TotalItemPrice} ₽)");
            string place = order.DeliveryType == "Pickup" ? $"ПВЗ: {order.PickupPointAddress}" : $"Адрес: {order.DeliveryAddress}";
            MessageBox.Show($"{place}\n\n" + string.Join("\n", lines), $"Заказ №{order.Id}");
        }
    }

    private async Task LoadAdminDataAsync()
    {
        AdminProductsGrid.ItemsSource = await ApiClientService.GetProductsAsync(includeHidden: true);
        AdminOrdersGrid.ItemsSource = await ApiClientService.GetAllOrdersAsync();
    }

    private async void AdminAddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(AdmProdPrice.Text, out var price) || !int.TryParse(AdmProdStock.Text, out var stock))
        {
            MessageBox.Show("Проверьте цену и остаток");
            return;
        }
        int catId = (AdmProdCat.SelectedItem as CategoryItem)?.Id ?? 1;
        await ApiClientService.CreateProductAsync(new
        {
            name = AdmProdName.Text,
            price,
            description = "Добавлено администратором",
            categoryId = catId,
            imagePath = AdmProdImg.Text,
            stockQuantity = stock,
            packQuantity = 1,
            isAvailable = true
        });
        await LoadAdminDataAsync();
        await LoadCatalogAsync();
    }

    private async void AdminToggleProduct_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is ProductItem p)
        {
            await ApiClientService.SetProductAvailabilityAsync(p.Id, !p.IsAvailable);
            await LoadAdminDataAsync();
            await LoadCatalogAsync();
        }
    }

    private async void AdminAddCategory_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AdmCatName.Text)) return;
        await ApiClientService.CreateCategoryAsync(AdmCatName.Text);
        AdmCatName.Clear();
        await RefreshAllAsync();
    }

    private async void AdminAddPvz_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(AdmPvzAddress.Text)) return;
        await ApiClientService.CreatePickupPointAsync(AdmPvzAddress.Text, AdmPvzHours.Text);
        AdmPvzAddress.Clear();
        await RefreshAllAsync();
    }

    private async void AdminChangeStatus_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.DataContext is OrderItemData order && int.TryParse(btn.Tag?.ToString(), out int status))
        {
            await ApiClientService.UpdateOrderStatusAsync(order.Id, status);
            await LoadAdminDataAsync();
        }
    }
}
