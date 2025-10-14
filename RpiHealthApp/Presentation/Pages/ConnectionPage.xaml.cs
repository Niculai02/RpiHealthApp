using RpiHealthApp.Presentation.ViewModels;

namespace RpiHealthApp.Presentation.Pages;

public partial class ConnectionPage : ContentPage
{
	public ConnectionPage(ConnectionViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}