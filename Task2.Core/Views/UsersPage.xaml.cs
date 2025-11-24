using Task2.Core.ViewModels;

namespace Task2.Core.Views;

public partial class UsersPage : ContentPage
{
    private readonly UsersViewModel _viewModel;

	public UsersPage(UsersViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Trigger loading users when page appears
        if (_viewModel.LoadUsersCommand.CanExecute(null))
        {
            _viewModel.LoadUsersCommand.Execute(null);
        }
    }
}

