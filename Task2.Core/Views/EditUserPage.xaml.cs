using Task2.Core.ViewModels;

namespace Task2.Core.Views;

public partial class EditUserPage : ContentPage
{
	public EditUserPage(EditUserViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
}

