using System.Windows;
using PrimeMarketplace.Wpf.Services;

namespace PrimeMarketplace.Wpf.Views;

public partial class AuthWindow : Window
{
    public AuthWindow()
    {
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var res = await ApiClientService.LoginAsync(LoginBox.Text, PasswordBox.Password);
        if (!res.Ok)
        {
            MessageBox.Show(res.Message, "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
        Close();
    }

    private async void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        var res = await ApiClientService.RegisterAsync(RegLoginBox.Text, RegPasswordBox.Password, RegConfirmBox.Password);
        MessageBox.Show(res.Message, res.Ok ? "Успех" : "Ошибка", MessageBoxButton.OK, res.Ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        ApiClientService.Logout();
        DialogResult = true;
        Close();
    }
}
