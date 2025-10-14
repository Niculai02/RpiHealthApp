using RpiHealthApp.Presentation.ViewModels;

namespace RpiHealthApp.Presentation.Pages;

public partial class HistoryPage : ContentPage
{
	public HistoryPage(HistoryViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}