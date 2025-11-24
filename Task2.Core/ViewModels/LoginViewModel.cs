using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Task2.Core.Views;

namespace Task2.Core.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string email;

    [ObservableProperty]
    private string password;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlertAsync("Error", "Please enter email and password", "OK");
            return;
        }

        // Simple validation as per requirements
        // In a real app, we would check against DB or API
        
        // Navigate to Users Page
        // Using absolute route to switch main page
        await Shell.Current.GoToAsync($"//{nameof(UsersPage)}");
    }
}

