using Task2.Core.Views;

namespace Task2.Core;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        Routing.RegisterRoute(nameof(EditUserPage), typeof(EditUserPage));
	}
}
