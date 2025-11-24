using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Task2.Core.Models;
using Task2.Core.Services;
using Task2.Core.Views;

namespace Task2.Core.ViewModels;

public partial class UsersViewModel : ObservableObject
{
    private readonly IUserService _userService;

    [ObservableProperty]
    private bool isBusy;

    public ObservableCollection<User> Users { get; } = new();

    public UsersViewModel(IUserService userService)
    {
        _userService = userService;
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var users = await _userService.GetUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Unable to load users: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddUserAsync()
    {
        await Shell.Current.GoToAsync(nameof(EditUserPage));
    }

    [RelayCommand]
    private async Task EditUserAsync(User user)
    {
        if (user == null) return;

        await Shell.Current.GoToAsync($"{nameof(EditUserPage)}?UserId={user.Id}");
    }
}

