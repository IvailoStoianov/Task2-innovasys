using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Task2.Core.Models;
using Task2.Core.Services;

namespace Task2.Core.ViewModels;

[QueryProperty(nameof(UserId), "UserId")]
public partial class EditUserViewModel : ObservableObject
{
    private readonly IUserService _userService;

    [ObservableProperty]
    private int userId;

    [ObservableProperty]
    private User user;

    public EditUserViewModel(IUserService userService)
    {
        _userService = userService;
        User = new User(); // Default empty user for adding
    }

    partial void OnUserIdChanged(int value)
    {
        LoadUserAsync(value);
    }

    private async void LoadUserAsync(int id)
    {
        try
        {
            var u = await _userService.GetUserAsync(id);
            if (u != null)
            {
                User = u;
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load user: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Validate
        if (string.IsNullOrWhiteSpace(User.Name) || string.IsNullOrWhiteSpace(User.Username))
        {
            await Shell.Current.DisplayAlertAsync("Validation Error", "Name and Username are required.", "OK");
            return;
        }

        try
        {
            await _userService.SaveUserAsync(User);
            await Shell.Current.DisplayAlertAsync("Success", "User saved successfully", "OK");
            await Shell.Current.GoToAsync(".."); // Go back
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to save user: {ex.Message}", "OK");
        }
    }
}

